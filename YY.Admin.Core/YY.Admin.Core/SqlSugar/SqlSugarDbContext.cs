using Microsoft.Extensions.Configuration;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Yitter.IdGenerator;
using YY.Admin.Core.Models;
using YY.Admin.Core.Option;

namespace YY.Admin.Core.SqlSugar
{
    public class SqlSugarDbContext : ISqlSugarDbContext
    {
        public SqlSugarScope Db { get; }
        private readonly DbConnectionOptions _dbConnectionOptions;

        public SqlSugarDbContext(DbConnectionOptions dbConnectionOptions)
        {
            _dbConnectionOptions= dbConnectionOptions;
            // 注册雪花Id
            var snowIdOpt = new IdGeneratorOptions
            {
                // 扩展 WorkerId 位数至 12 位 (0-4095)
                WorkerIdBitLength = 12,

                // 减少序列号位数保持 64 位总长
                SeqBitLength = 8,

                // 调整时间戳位数 (仍可支持 68 年)
                BaseTime = DateTime.Now.AddYears(-30)
            };
            YitIdHelper.SetIdGenerator(snowIdOpt);

            // 自定义 SqlSugar 雪花ID算法
            SnowFlakeSingle.WorkId = snowIdOpt.WorkerId;
            StaticConfig.CustomSnowFlakeFunc = () =>
            {
                return YitIdHelper.NextId();
            };
            // 动态表达式 SqlFunc 支持，https://www.donet5.com/Home/Doc?typeId=2569
            StaticConfig.DynamicExpressionParserType = typeof(DynamicExpressionParser);
            StaticConfig.DynamicExpressionParsingConfig = new ParsingConfig
            {
                CustomTypeProvider = new SqlSugarTypeProvider()
            };

           // Db = new SqlSugarScope(SetDbConfig(_dbConnectionOptions));

            Db.Aop.OnLogExecuting = (sql, pars) =>
            {
                var log = $"【{DateTime.Now}——执行SQL】\r\n{UtilMethods.GetNativeSql(sql, pars)}\r\n";
                var originColor = Console.ForegroundColor;
                if (sql.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
                    Console.ForegroundColor = ConsoleColor.Green;
                if (sql.StartsWith("UPDATE", StringComparison.OrdinalIgnoreCase) || sql.StartsWith("INSERT", StringComparison.OrdinalIgnoreCase))
                    Console.ForegroundColor = ConsoleColor.Yellow;
                if (sql.StartsWith("DELETE", StringComparison.OrdinalIgnoreCase))
                    Console.ForegroundColor = ConsoleColor.Red;
                Debug.WriteLine(log);
                Console.ForegroundColor = originColor;
            };
            Db.Aop.OnError = ex =>
            {
                if (ex.Parametres == null) return;
                var log = $"【{DateTime.Now}——错误SQL】\r\n{UtilMethods.GetNativeSql(ex.Sql, (SugarParameter[])ex.Parametres)}\r\n";
                Debug.WriteLine(log);
            };
            Db.Aop.OnLogExecuted = (sql, pars) =>
            {
                // 执行时间超过5秒时
                if (!(Db.Ado.SqlExecutionTime.TotalSeconds > 5)) return;

                var fileName = Db.Ado.SqlStackTrace.FirstFileName; // 文件名
                var fileLine = Db.Ado.SqlStackTrace.FirstLine; // 行号
                var firstMethodName = Db.Ado.SqlStackTrace.FirstMethodName; // 方法名
                var log = $"【{DateTime.Now}——超时SQL】\r\n【所在文件名】：{fileName}\r\n【代码行数】：{fileLine}\r\n【方法名】：{firstMethodName}\r\n" + $"【SQL语句】：{UtilMethods.GetNativeSql(sql, pars)}";
                Debug.WriteLine(log);
            };
        }
        public static DbConnectionConfig SetDbConfig(DbConnectionConfig config)
        {

            if (config.DbSettings.EnableConnStringEncrypt)
                config.ConnectionString = CryptogramUtil.Decrypt(config.ConnectionString);

            var configureExternalServices = new ConfigureExternalServices
            {
                EntityNameService = (type, entity) => // 处理表
                {
                    entity.IsDisabledDelete = true; // 禁止删除非 sqlsugar 创建的列
                                                    // 只处理贴了特性[SugarTable]表
                    if (!type.GetCustomAttributes<SugarTable>().Any())
                        return;
                    if (config.DbSettings.EnableUnderLine && !entity.DbTableName.Contains('_'))
                        entity.DbTableName = UtilMethods.ToUnderLine(entity.DbTableName); // 驼峰转下划线
                },
                EntityService = (type, column) => // 处理列
                {
                    // 只处理贴了特性[SugarColumn]列
                    if (!type.GetCustomAttributes<SugarColumn>().Any())
                        return;
                    if (new NullabilityInfoContext().Create(type).WriteState is NullabilityState.Nullable)
                        column.IsNullable = true;
                    if (config.DbSettings.EnableUnderLine && !column.IsIgnore && !column.DbColumnName.Contains('_'))
                        column.DbColumnName = UtilMethods.ToUnderLine(column.DbColumnName); // 驼峰转下划线
                },
            };
            config.ConfigureExternalServices = configureExternalServices;
            config.InitKeyType = InitKeyType.Attribute;
            config.IsAutoCloseConnection = true;
            config.MoreSettings = new ConnMoreSettings
            {
                IsAutoRemoveDataCache = true, // 启用自动删除缓存，所有增删改会自动调用.RemoveDataCache()
                IsAutoDeleteQueryFilter = true, // 启用删除查询过滤器
                IsAutoUpdateQueryFilter = true, // 启用更新查询过滤器
                SqlServerCodeFirstNvarchar = true // 采用Nvarchar
            };

            // 若库类型是人大金仓则默认设置PG模式
            if (config.DbType == DbType.Kdbndp)
                config.MoreSettings.DatabaseModel = DbType.PostgreSQL; // 配置PG模式主要是兼容系统表差异

            // 若库类型是Oracle则默认主键名字和参数名字最大长度
            if (config.DbType == DbType.Oracle)
                config.MoreSettings.MaxParameterNameLength = 30;
            return config;
        }
        public void InitializeDatabase()
        {
            Db.CodeFirst.InitTables(typeof(User));
        }
    }
}
