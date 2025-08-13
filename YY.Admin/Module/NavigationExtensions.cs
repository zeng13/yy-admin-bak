using YY.Admin.ViewModels;
using YY.Admin.Views;
using YY.Admin.Views.SysManage;

namespace YY.Admin
{
    public static class NavigationExtensions
    {
        /// <summary>
        /// 注册导航
        /// </summary>
        public static void AddNavigation(this IContainerRegistry containerRegistry)
        {
            // 注册404视图
            containerRegistry.RegisterForNavigation<NotFoundView>("NotFoundView");
            containerRegistry.RegisterForNavigation<DashboardView>("DashboardView");
            //containerRegistry.RegisterForNavigation<RoleManagementView>("RoleManagementView");
            //containerRegistry.RegisterForNavigation<PermissionManagementView>("PermissionManagementView");
            //containerRegistry.RegisterForNavigation<OrderManagementView>("OrderManagementView");
            //containerRegistry.RegisterForNavigation<ProductManagementView>("ProductManagementView");
            //containerRegistry.RegisterForNavigation<ReportView>("ReportView");
            //containerRegistry.RegisterForNavigation<MonitorView>("MonitorView");
            // 窗口注册
            containerRegistry.RegisterForNavigation<LoginWindow, LoginViewModel>();
            containerRegistry.RegisterForNavigation<MainWindow, MainViewModel>();
            // 注册视图（页面）
            containerRegistry.RegisterForNavigation<UserManagementView>();
            containerRegistry.RegisterForNavigation<RoleManagementView>();
        }
    }
}
