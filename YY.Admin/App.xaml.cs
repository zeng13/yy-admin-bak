
using System.Windows;
using YY.Admin.ViewModels.Login;
using YY.Admin.ViewModels;
using YY.Admin.Views;
using YY.Admin.Core.SqlSugar;
using YY.Admin.Application.Service;
using Microsoft.Extensions.Configuration;
using System.IO;
using YY.Admin.Setup;
using YY.Admin.Application.Service.Config;
using YY.Admin.EventBus;
using YY.Admin.Filter;
namespace YY.Admin
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        private IConfiguration _configuration;
        protected override Window CreateShell()
        {
            return Container.Resolve<LoginWindow>();
        }
        protected override void OnStartup(StartupEventArgs e)
        {
            // 构建配置
            _configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("./Configuration/appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            base.OnStartup(e);
        }
        //注册
        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            //后续调整为配置依赖注入（Prism Module）
            // 注册错误处理
            containerRegistry.RegisterSingleton<IErrorHandler, ErrorHandler>();
            containerRegistry.RegisterSingleton<GlobalExceptionHandler>();

            // 注册事件聚合器（Prism自带）
            containerRegistry.RegisterSingleton<IEventAggregator, EventAggregator>();

            //项目配置选项
            containerRegistry.AddProjectOptions(_configuration);
            // 注册缓存服务
            containerRegistry.AddNewLifeCache(_configuration);
            // 注册数据库上下文
            containerRegistry.RegisterSingleton<ISqlSugarDbContext, SqlSugarDbContext>();

            // 服务注册
            containerRegistry.RegisterSingleton<ISysAuthService, SysAuthService>();
            containerRegistry.RegisterSingleton<ISysUserService, SysUserService>();
            containerRegistry.RegisterSingleton<ISysConfigService, SysConfigService>();



            // 注册所有需要导航的视图
            containerRegistry.RegisterForNavigation<DashboardView>("DashboardView");
            containerRegistry.RegisterForNavigation<UserManagementView>("UserManagementView");
            //containerRegistry.RegisterForNavigation<RoleManagementView>("RoleManagementView");
            //containerRegistry.RegisterForNavigation<PermissionManagementView>("PermissionManagementView");
            //containerRegistry.RegisterForNavigation<OrderManagementView>("OrderManagementView");
            //containerRegistry.RegisterForNavigation<ProductManagementView>("ProductManagementView");
            //containerRegistry.RegisterForNavigation<ReportView>("ReportView");
            //containerRegistry.RegisterForNavigation<MonitorView>("MonitorView");

            // 窗口注册
            containerRegistry.RegisterForNavigation<LoginWindow, LoginViewModel>();
            containerRegistry.RegisterForNavigation<MainWindow, MainViewModel>();
        }
        protected override void OnInitialized()
        {
            base.OnInitialized();

            // 初始化全局异常处理（通过解析触发构造函数注册）
            Container.Resolve<GlobalExceptionHandler>();
        }

    }

}
