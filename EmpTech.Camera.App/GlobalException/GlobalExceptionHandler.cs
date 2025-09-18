using System;
using System.IO;
using System.Threading.Tasks;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Avalonia.Threading;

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
            try
            {
                HandleExceptionAsync(exception).Wait();
            }
            catch (Exception ex)
            {
                // 如果UI线程也无法访问，则使用默认处理机制
                Console.WriteLine($"Failed to handle exception in UI thread: {ex}");
            }
        }

        /// <summary>
        /// 处理未观察到的任务异常
        /// </summary>
        public static void HandleUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            HandleExceptionAsync(e.Exception).Wait();
            e.SetObserved(); // 标记异常已处理，防止应用程序崩溃
        }

        /// <summary>
        /// 处理异常
        /// </summary>
        private static async Task HandleExceptionAsync(Exception exception)
        {
            try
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

                    return;
                }

                // 如果无法通过DI获取服务，则使用默认处理
                HandleExceptionWithDefaultMechanism(exception);
            }
            catch (Exception ex)
            {
                // 确保异常处理本身不会导致应用程序崩溃
                HandleExceptionWithDefaultMechanism(ex);
            }
        }

        /// <summary>
        /// 使用默认机制处理异常
        /// </summary>
        private static void HandleExceptionWithDefaultMechanism(Exception exception)
        {
            // 在这里可以记录日志或执行其他默认处理逻辑
            // 注意：不要使用MessageBox.Show，因为这可能在某些环境下不可用
            Console.WriteLine($"Unhandled exception: {exception}");

            // 可以考虑将异常信息写入日志文件
            try
            {
                // 简单的日志记录
                var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Unhandled exception: {exception}\n";
                File.AppendAllText("error.log", logMessage);
            }
            catch
            {
                // 忽略日志记录失败
            }
        }
    }
}