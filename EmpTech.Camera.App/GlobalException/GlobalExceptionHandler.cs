using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Avalonia.Threading;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 全局异常处理器
    /// </summary>
    public static class GlobalExceptionHandler
    {
        // 用于去重，防止同一个异常被重复处理
        private static readonly ConcurrentDictionary<Exception, byte> _handledExceptions = new();

        /// <summary>
        /// 处理UI异常
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public static void HanDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                _ = HandleExceptionAsync(e.Exception);
                e.Handled = true;
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
                throw;
            }
        }

        /// <summary>
        /// 处理未观察到的任务异常
        /// </summary>
        public static void HandleUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            try
            {
                _ = HandleExceptionAsync(e.Exception);
                e.SetObserved();
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
                throw;
            }
        }

        /// <summary>
        /// 处理未捕获的异常
        /// </summary>
        public static void HandleUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is not Exception exception) return;
            _ = HandleExceptionAsync(exception);
        }

        /// <summary>
        /// 处理异常
        /// </summary>
        private static async Task HandleExceptionAsync(Exception exception)
        {
            try
            {
                // 避免同一个异常重复处理
                if (!_handledExceptions.TryAdd(exception, 0))
                    return;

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
            finally
            {
                _handledExceptions.TryRemove(exception, out _);
            }
        }
    }
}