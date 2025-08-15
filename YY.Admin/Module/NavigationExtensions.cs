
using System.Windows;
using System.Windows.Media;
using YY.Admin.ViewModels;
using YY.Admin.ViewModels.Dialogs;
using YY.Admin.Views;
using YY.Admin.Views.Dialogs;
using YY.Admin.Views.SysManage;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;

namespace YY.Admin
{
    public static class NavigationExtensions
    {
        /// <summary>
        /// 注册导航
        /// </summary>
        public static void AddNavigation(this IContainerRegistry containerRegistry)
        {
            // 注册对话框
            containerRegistry.RegisterDialog<AlertDialogView, AlertDialogViewModel>("AlertDialog");
            containerRegistry.RegisterDialog<SuccessDialogView, SuccessDialogViewModel>("SuccessDialog");
            containerRegistry.RegisterDialog<ErrorDialogView, ErrorDialogViewModel>("ErrorDialog");
            containerRegistry.RegisterDialog<WarningDialogView, WarningDialogViewModel>("WarningDialog");
            containerRegistry.RegisterDialog<ConfirmDialogView, ConfirmDialogViewModel>("ConfirmDialog");
            // 设置对话框样式
            containerRegistry.RegisterDialogWindow<DialogWindow>();
    
            containerRegistry.RegisterForNavigation<DashboardView>("DashboardView");
            // 注册404视图
            containerRegistry.RegisterForNavigation<NotFoundView>("NotFoundView");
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
    public class DialogWindow : Window, IDialogWindow
    {
        public DialogWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;         // 背景透明
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            SizeToContent = SizeToContent.WidthAndHeight;
            ResizeMode = ResizeMode.NoResize;
        }
        public IDialogResult Result { get; set; }
    }
    //public class DialogWindow : Window, IDialogWindow
    //{
    //    public DialogWindow()
    //    {
    //        //InitializeComponent();

    //        // 去掉最大化最小化
    //        ResizeMode = ResizeMode.NoResize;

    //        // 去掉右上角系统按钮
    //        WindowStyle = WindowStyle.None;
    //    }
    //    public IDialogResult Result { get; set; }
    //}
}
