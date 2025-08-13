using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using YY.Admin.Core;
using YY.Admin.Core.Extension;
using YY.Admin.Core.Util;
using YY.Admin.Views;

namespace YY.Admin.ViewModels
{
    public class BaseViewModel : BindableBase
    {
        private bool _isLoading;
        private string _title = string.Empty;

        /// <summary>
        ///加载
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }
        /// <summary>
        ///标题
        /// </summary>
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }
        private readonly IDialogService _dialogService;
        protected readonly IRegionManager _regionManager;
        /// <summary>
        /// 日志对象
        /// </summary>

        protected ILoggerService _logger;
        /// <summary>
        /// 依赖注入容器
        /// </summary>
        protected IContainerExtension _container { get; }
        /// <summary>
        /// 事件汇总器，用于发布或订阅事件
        /// </summary>
        protected IEventAggregator _eventAggregator;
        /// <summary>
        /// 区域管理器
        /// </summary>
        protected IRegionManager _RegionManager => _regionManager;

        protected BaseViewModel(IContainerExtension container)
        {
            _container = container;
            _logger = container.Resolve<ILoggerService>();
            _eventAggregator = container.Resolve<IEventAggregator>();
            this._dialogService = container.Resolve<IDialogService>();
            this._regionManager = container.Resolve<IRegionManager>();
        }

        /// <summary>
        /// 导航到指定Page
        /// </summary>
        /// <param name="regionName">区域名称</param>
        /// <param name="target">目标Page名称</param>
        /// <param name="navigationCallback">导航回调函数</param>
        protected void RequestNavigate(string regionName, string target, Action<NavigationResult> navigationCallback = null)
        {
            IRegion region = _regionManager.Regions[regionName];
            if (region == null) return;
            region.RemoveAll();
            if (navigationCallback != null)
                region.RequestNavigate(target, navigationCallback);
            else
                region.RequestNavigate(target);
        }
        
        protected void SetRegionManager(DependencyObject target)
        {
            RegionManager.SetRegionManager(target, _regionManager);
        }
        /// <summary>
        /// 安全导航到指定视图
        /// </summary>
        protected void SafeNavigate(string regionName, string targetView, NavigationParameters parameters = null)
        {
            ExecuteWithExceptionHandling(() =>
            {
                // 导航页面
                _regionManager.RequestNavigate(regionName, targetView, parameters);
            });
        }

        private void NavigationCompleted(NavigationResult result)
        {
            if (result.Success==false)
            {
                _logger.Error($"导航失败: {result.Exception.Message}", result.Exception);
               // ShowErrorDialog($"导航到 {result.Context.Uri} 失败");
            }
        }

        // ================== 日志功能封装 ==================
        protected void LogInfo(string message, [CallerMemberName] string caller = "")
            => _logger.Information($"[{GetType().Name}.{caller}] {message}");

        protected void LogWarning(string message, [CallerMemberName] string caller = "")
            => _logger.Warning($"[{GetType().Name}.{caller}] {message}");

        protected void LogError(string message, Exception ex = null, [CallerMemberName] string caller = "")
            => _logger.Error($"[{GetType().Name}.{caller}] {message}", ex);


        /// <summary>
        /// 异常处理封装
        /// </summary>
        /// <param name="asyncAction"></param>
        /// <param name="onFinally"></param>
        /// <returns></returns>
        protected async Task ExecuteAsync(Func<Task> asyncAction, Action onFinally = null)
        {
            try
            {
                IsLoading = true;
                await asyncAction();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
            finally
            {
                IsLoading = false;
                onFinally?.Invoke();
            }
        }

        protected void ExecuteWithExceptionHandling(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void HandleException(Exception ex)
        {
            LogError("操作发生异常", ex);
           // ShowErrorDialog($"操作异常: {ex.Message}");
        }

        /// <summary>
        /// 窗口管理
        /// </summary>
        /// <typeparam name="T"></typeparam>
        protected void SwitchMainWindow<T>() where T : Window
        {
            ExecuteWithExceptionHandling(() =>
            {
                var currentWindow = Application.Current.MainWindow;
                var newWindow = _container.Resolve<T>();

                Application.Current.MainWindow?.Hide();
                Application.Current.MainWindow = newWindow;
                newWindow.Show();

                currentWindow?.Close();
            });
        }

        /// <summary>
        /// 资源管理
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="resourceKey"></param>
        /// <returns></returns>
        /// <exception cref="ResourceNotFoundException"></exception>
        protected T GetResource<T>(string resourceKey)
        {
            if (Application.Current.TryFindResource(resourceKey) is T resource)
            {
                return resource;
            }
            throw new ResourceNotFoundException($"资源未找到: {resourceKey}");
        }
    }

    // 自定义异常类型
    public class ResourceNotFoundException : Exception
    {
        public ResourceNotFoundException(string message) : base(message) { }
    }
}
