using System;
using System.Threading.Tasks;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 异常对话框使用示例
    /// </summary>
    public class ExceptionDialogUsageExample
    {
        private readonly IDialogService _dialogService;
        private readonly IExceptionInfoService _exceptionInfoService;

        public ExceptionDialogUsageExample(
            IDialogService dialogService,
            IExceptionInfoService exceptionInfoService)
        {
            _dialogService = dialogService;
            _exceptionInfoService = exceptionInfoService;
        }

        /// <summary>
        /// 显示异常对话框示例
        /// </summary>
        /// <param name="errorCode">错误码</param>
        /// <param name="exception">异常对象</param>
        public async Task ShowExceptionDialogAsync(string errorCode, Exception exception)
        {
            // 获取异常信息
            var exceptionInfo = _exceptionInfoService.GetExceptionInfo(errorCode);
            
            // 显示异常对话框
            var result = await _dialogService.ShowDialogAsync<ExceptionDialogModel>();
            
            // 设置异常信息
            // 注意：ShowDialogAsync返回的是DialogResult，而不是DialogModelBase
            // 我们需要通过服务定位器获取dialog model实例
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
        }

        /// <summary>
        /// 使用预定义异常显示异常对话框示例
        /// </summary>
        /// <param name="exception">业务异常</param>
        public async Task ShowExceptionDialogAsync(EmpTechException exception)
        {
            // 获取异常信息
            var exceptionInfo = _exceptionInfoService.GetExceptionInfo(exception.ErrorCode);
            
            // 显示异常对话框
            var result = await _dialogService.ShowDialogAsync<ExceptionDialogModel>();
            
            // 设置异常信息
            // 注意：ShowDialogAsync返回的是DialogResult，而不是DialogModelBase
            // 我们需要通过服务定位器获取dialog model实例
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
        }
    }
}