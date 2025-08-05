using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YY.Admin.Application.Service.Config;
using YY.Admin.Application.Service;
using YY.Admin.Core;

namespace YY.Admin
{
    public static class ServiceExtensions
    {
        /// <summary>
        /// 注册服务
        /// </summary>
        public static void AddService(this IContainerRegistry containerRegistry)
        {
            // 注册日志服务为单例
            containerRegistry.RegisterSingleton<ILoggerService, SerilogLoggerService>();
            containerRegistry.RegisterSingleton<ISysAuthService, SysAuthService>();
            containerRegistry.RegisterSingleton<ISysUserService, SysUserService>();
            containerRegistry.RegisterSingleton<ISysConfigService, SysConfigService>();
        }
    }
}
