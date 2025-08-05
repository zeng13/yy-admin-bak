using YY.Admin.Views;
using YY.Admin.Application.Service;
using static YY.Admin.Core.SysUserEvents;
using YY.Admin.Core;
using YY.Admin.EventBus;

namespace YY.Admin.ViewModels.Login
{
    // ViewModels/LoginViewModel.cs
    public class LoginViewModel : BaseViewModel
    {
        private readonly ISysAuthService _authService;
        private readonly IRegionManager _regionManager;
        private string _username = "admin";
        private string _password = "123456";
        private bool _rememberMe;
        private string _loginMessage = string.Empty;
        private readonly ILoggerService _logger;
        private readonly SysUserEventSubscriber _userEvent;
        public LoginViewModel(
            ISysAuthService authService,
            IRegionManager regionManager,
            ILoggerService logger,
            SysUserEventSubscriber subscriber)
        {
            _authService = authService;
            _regionManager = regionManager;
            Title = "系统登录";

            LoginCommand = new DelegateCommand(async () => await LoginAsync(), CanLogin)
                .ObservesProperty(() => Username)
                .ObservesProperty(() => Password)
                .ObservesProperty(() => IsLoading);
            _logger = logger;
            _userEvent= subscriber;
            _userEvent.SubscribeEvents();
        }

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public bool RememberMe
        {
            get => _rememberMe;
            set => SetProperty(ref _rememberMe, value);
        }

        public string LoginMessage
        {
            get => _loginMessage;
            set => SetProperty(ref _loginMessage, value);
        }

        public DelegateCommand LoginCommand { get; }

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   !IsLoading;
        }

        private async Task LoginAsync()
        {
            IsLoading = true;
            LoginMessage = string.Empty;

            try
            {
                var request = new LoginInput
                {
                    Username = Username,
                    Password = Password,
                    RememberMe = RememberMe
                };

                var response = await _authService.LoginAsync(request);

                if (response.Success)
                {
                   // 登录成功，打开主窗口
                   var container = ContainerLocator.Current;
                    var mainWindow = container.Resolve<MainWindow>();
                    System.Windows.Application.Current.MainWindow?.Hide();
                    System.Windows.Application.Current.MainWindow = mainWindow;
                    //把窗口和RegionManager 绑定一下即可
                    RegionManager.SetRegionManager(mainWindow, _regionManager);
                    mainWindow.Show();
                }
                else
                {
                    LoginMessage = response.Message;
                }
            }
            catch (Exception ex)
            {
                LoginMessage = $"登录出错：{ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}