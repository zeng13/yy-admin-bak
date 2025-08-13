using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YY.Admin.ViewModels;
using YY.Admin.ViewModels.Base;
using YY.Admin.Views;
using YY.Admin.Views.Base;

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

            containerRegistry.RegisterForNavigation<BaseDataGridView, BaseDataGridViewModel>();
        }
    }
}
