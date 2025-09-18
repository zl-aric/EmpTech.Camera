using System;
using System.Threading.Tasks;
using Avalonia.Threading;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 异常对话框助手类
    /// </summary>
    public static class ExceptionDialogHelper
    {
        /// <summary>
        /// 在UI线程中显示异常对话框
        /// </summary>
        public static async Task<DialogResult> ShowExceptionDialogAsync(
            string errorCode,
            string message,
            string details,
            string solution)
        {
            Console.WriteLine($"ShowExceptionDialogAsync called with errorCode: {errorCode}, message: {message}");
            
            if (App.Services == null)
            {
                Console.WriteLine("App.Services is null");
                return DialogResult.None;
            }

            var dialogModel = App.Services.GetService(typeof(ExceptionDialogModel)) as ExceptionDialogModel;
            if (dialogModel == null)
            {
                Console.WriteLine("Failed to get ExceptionDialogModel from service provider");
                return DialogResult.None;
            }

            Console.WriteLine($"Got ExceptionDialogModel: {dialogModel != null}");
            dialogModel.SetExceptionInfo(errorCode, message, details, solution);

            var dialogService = App.Services.GetService(typeof(IDialogService)) as IDialogService;
            if (dialogService == null)
            {
                Console.WriteLine("Failed to get IDialogService from service provider");
                return DialogResult.None;
            }

            Console.WriteLine($"Got IDialogService: {dialogService != null}");
            
            // 确保在UI线程中执行
            if (Dispatcher.UIThread.CheckAccess())
            {
                // 已经在UI线程中，可以直接执行
                Console.WriteLine("Already in UI thread, showing dialog...");
                try
                {
                    Console.WriteLine("About to call dialogService.ShowDialogAsync");
                    var result = await dialogService.ShowDialogAsync(dialogModel);
                    Console.WriteLine($"Dialog result: {result}");
                    return result;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error showing exception dialog: {ex}");
                    return DialogResult.None;
                }
            }
            else
            {
                // 不在UI线程中，需要调度到UI线程执行
                Console.WriteLine("Not in UI thread, scheduling to UI thread...");
                try
                {
                    // 使用InvokeAsync调度到UI线程并等待结果
                    var result = await Dispatcher.UIThread.InvokeAsync(async () =>
                    {
                        try
                        {
                            Console.WriteLine("In UI thread context, about to call dialogService.ShowDialogAsync");
                            var dialogResult = await dialogService.ShowDialogAsync(dialogModel);
                            Console.WriteLine($"Dialog result: {dialogResult}");
                            return dialogResult;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error showing exception dialog: {ex}");
                            return DialogResult.None;
                        }
                    });
                    
                    return result; // 不需要await，因为result已经是DialogResult类型
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error scheduling exception dialog to UI thread: {ex}");
                    return DialogResult.None;
                }
            }
        }
    }
}