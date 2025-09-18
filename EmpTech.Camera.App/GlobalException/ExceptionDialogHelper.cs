using System;
using System.Threading.Tasks;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 异常对话框助手类
    /// </summary>
    public static class ExceptionDialogHelper
    {
        /// <summary>
        /// 显示异常对话框
        /// </summary>
        /// <param name="dialogService">对话框服务</param>
        /// <param name="exceptionInfoService">异常信息服务</param>
        /// <param name="exception">业务异常</param>
        /// <returns>对话框结果</returns>
        public static async Task<DialogResult> ShowExceptionDialogAsync(
            IDialogService dialogService,
            IExceptionInfoService exceptionInfoService,
            EmpTechException exception)
        {
            // 获取异常信息
            var exceptionInfo = exceptionInfoService.GetExceptionInfo(exception.ErrorCode);
            
            // 显示异常对话框
            var result = await dialogService.ShowDialogAsync<ExceptionDialogModel>();
            
            // 设置异常信息
            if (App.Services != null)
            {
                var dialogModel = App.Services.GetService(typeof(ExceptionDialogModel)) as ExceptionDialogModel;
                if (dialogModel != null)
                {
                    dialogModel.SetExceptionInfo(
                        exceptionInfo.ErrorCode,
                        exceptionInfo.Message,
                        exception.ToString(),
                        exceptionInfo.Solution
                    );
                }
            }
            
            return result;
        }

        /// <summary>
        /// 显示异常对话框
        /// </summary>
        /// <param name="dialogService">对话框服务</param>
        /// <param name="exceptionInfoService">异常信息服务</param>
        /// <param name="errorCode">错误码</param>
        /// <param name="exception">异常对象</param>
        /// <returns>对话框结果</returns>
        public static async Task<DialogResult> ShowExceptionDialogAsync(
            IDialogService dialogService,
            IExceptionInfoService exceptionInfoService,
            string errorCode,
            Exception exception)
        {
            // 获取异常信息
            var exceptionInfo = exceptionInfoService.GetExceptionInfo(errorCode);
            
            // 显示异常对话框
            var result = await dialogService.ShowDialogAsync<ExceptionDialogModel>();
            
            // 设置异常信息
            if (App.Services != null)
            {
                var dialogModel = App.Services.GetService(typeof(ExceptionDialogModel)) as ExceptionDialogModel;
                if (dialogModel != null)
                {
                    dialogModel.SetExceptionInfo(
                        exceptionInfo.ErrorCode,
                        exceptionInfo.Message,
                        exception.ToString(),
                        exceptionInfo.Solution
                    );
                }
            }
            
            return result;
        }
    }
}