using System;
using System.Threading.Tasks;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 全局异常处理器
    /// </summary>
    public static class GlobalExceptionHandler
    {
        /// <summary>
        /// 处理未捕获的异常
        /// </summary>
        public static void HandleUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is not Exception exception) return;
            HandleExceptionAsync(exception).Wait();
        }

        /// <summary>
        /// 处理未观察到的任务异常
        /// </summary>
        public static void HandleUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            HandleExceptionAsync(e.Exception).Wait();
            e.SetObserved();
        }

        /// <summary>
        /// 处理异常
        /// </summary>
        private static async Task HandleExceptionAsync(Exception exception)
        {
            // 获取异常处理服务
            var serviceProvider = App.Services;
            var exceptionHandlingService = serviceProvider?.GetService<IEnhancedExceptionHandlingService>();
            if (exceptionHandlingService != null)
            {
                if (exception is EmpTechException empTechException)
                {
                    await exceptionHandlingService.HandleExceptionAsync(empTechException);
                }
                else
                {
                    await exceptionHandlingService.HandleExceptionAsync(exception);
                }
            }
        }
    }
}