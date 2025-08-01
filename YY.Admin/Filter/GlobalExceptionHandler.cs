using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using YY.Admin.Core.BusinessException;
using YY.Admin.EventBus;

namespace YY.Admin.Filter
{
    public class GlobalExceptionHandler
    {
        private readonly IErrorHandler _errorHandler;

        public GlobalExceptionHandler(IErrorHandler errorHandler)
        {
            _errorHandler = errorHandler;

            // 注册全局异常处理
           System.Windows.Application.Current.DispatcherUnhandledException += OnDispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            _errorHandler.HandleError(e.Exception);
            e.Handled = true; // 标记为已处理
        }

        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                _errorHandler.HandleError(ex);
            }
        }

        private void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            _errorHandler.HandleError(e.Exception);
            e.SetObserved(); // 标记为已观察
        }
    }
}
