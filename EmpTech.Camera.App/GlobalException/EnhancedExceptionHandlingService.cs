using System;
using System.Threading.Tasks;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.ViewModels;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 增强型异常处理服务实现
    /// </summary>
    public class EnhancedExceptionHandlingService : IEnhancedExceptionHandlingService
    {
        private readonly INavigationService _navigationService;
        private readonly IExceptionInfoService _exceptionInfoService;
        private readonly ILocalizationService _languageService;
        private readonly IDialogService _dialogService;

        public EnhancedExceptionHandlingService(
            INavigationService navigationService,
            IExceptionInfoService exceptionInfoService,
            ILocalizationService languageService,
            IDialogService dialogService)
        {
            _navigationService = navigationService;
            _exceptionInfoService = exceptionInfoService;
            _languageService = languageService;
            _dialogService = dialogService;
        }

        /// <summary>
        /// 处理业务异常
        /// </summary>
        public async Task HandleExceptionAsync(EmpTechException exception)
        {
            var exceptionInfo = _exceptionInfoService.GetExceptionInfo(exception.ErrorCode);
            var details = exception.ToString();

            switch (exceptionInfo.Severity)
            {
                case ExceptionNotifyType.UserRecoverable:
                    await HandleUserRecoverableExceptionAsync(exceptionInfo, details);
                    break;
                case ExceptionNotifyType.AdminRequired:
                    await HandleAdminRequiredExceptionAsync(exceptionInfo, details);
                    break;
                case ExceptionNotifyType.SystemUnavailable:
                    await HandleSystemUnavailableExceptionAsync(exceptionInfo, details);
                    break;
            }

            await LogExceptionAsync(exception);
        }

        /// <summary>
        /// 处理一般异常
        /// </summary>
        public async Task HandleExceptionAsync(Exception exception,
            string errorCode = EmpTechException.DefaultErrorCode)
        {
            if (exception is EmpTechException empTechException)
            {
                await HandleExceptionAsync(empTechException);
                return;
            }

            var exceptionInfo = _exceptionInfoService.GetExceptionInfo(errorCode);
            var details = exception.ToString();

            switch (exceptionInfo.Severity)
            {
                case ExceptionNotifyType.UserRecoverable:
                    await HandleUserRecoverableExceptionAsync(exceptionInfo, details);
                    break;
                case ExceptionNotifyType.AdminRequired:
                    await HandleAdminRequiredExceptionAsync(exceptionInfo, details);
                    break;
                case ExceptionNotifyType.SystemUnavailable:
                    await HandleSystemUnavailableExceptionAsync(exceptionInfo, details);
                    break;
            }

            await LogExceptionAsync(exception, errorCode);
        }

        /// <summary>
        /// 处理用户可恢复的异常
        /// </summary>
        public async Task HandleUserRecoverableExceptionAsync(ExceptionInfo exceptionInfo, string details = null)
        {
            var localizedMessage =
                _languageService.GetString($"Error.{exceptionInfo.ErrorCode}") ?? exceptionInfo.Message;
            var localizedSolution = _languageService.GetString($"Solution.{exceptionInfo.ErrorCode}") ??
                                    exceptionInfo.Solution;

            // 对于用户可恢复的异常，显示弹框而不是导航到异常页面
            if (App.Services != null)
            {
                var dialogModel = App.Services.GetService(typeof(ExceptionDialogModel)) as ExceptionDialogModel;
                if (dialogModel != null)
                {
                    dialogModel.SetExceptionInfo(
                        exceptionInfo.ErrorCode,
                        localizedMessage,
                        details ?? string.Empty,
                        localizedSolution
                    );

                    var result = await _dialogService.ShowDialogAsync<ExceptionDialogModel>();
                    // 根据用户选择处理结果（重试或取消）
                    if (result == DialogResult.Ok)
                    {
                        // 用户选择重试，可以在这里添加重试逻辑
                    }
                    else
                    {
                        // 用户选择取消，可以在这里添加取消逻辑
                    }

                    return;
                }
            }
        }

        /// <summary>
        /// 处理需要管理员处理的异常
        /// </summary>
        public async Task HandleAdminRequiredExceptionAsync(ExceptionInfo exceptionInfo, string details = null)
        {
            var localizedMessage =
                _languageService.GetString($"Error.{exceptionInfo.ErrorCode}") ?? exceptionInfo.Message;
            var localizedSolution = _languageService.GetString($"Solution.{exceptionInfo.ErrorCode}") ??
                                    exceptionInfo.Solution;
            // 对于用户可恢复的异常，显示弹框而不是导航到异常页面
            if (App.Services != null)
            {
                var dialogModel = App.Services.GetService(typeof(ExceptionDialogModel)) as ExceptionDialogModel;
                if (dialogModel != null)
                {
                    dialogModel.SetExceptionInfo(
                        exceptionInfo.ErrorCode,
                        localizedMessage,
                        details ?? string.Empty,
                        localizedSolution
                    );

                    var result = await _dialogService.ShowDialogAsync(dialogModel);
                    // 根据用户选择处理结果（重试或取消）
                    if (result == DialogResult.Ok)
                    {
                        // 用户选择重试，可以在这里添加重试逻辑
                    }
                    else
                    {
                        // 用户选择取消，可以在这里添加取消逻辑
                    }

                    return;
                }
            }
        }

        /// <summary>
        /// 处理系统不可用异常
        /// </summary>
        public async Task HandleSystemUnavailableExceptionAsync(ExceptionInfo exceptionInfo, string details = null)
        {
            var localizedMessage =
                _languageService.GetString($"Error.{exceptionInfo.ErrorCode}") ?? exceptionInfo.Message;
            var localizedSolution = _languageService.GetString($"Solution.{exceptionInfo.ErrorCode}") ??
                                    exceptionInfo.Solution;
            // 对于用户可恢复的异常，显示弹框而不是导航到异常页面
            if (App.Services != null)
            {
                var dialogModel = App.Services.GetService(typeof(ExceptionDialogModel)) as ExceptionDialogModel;
                if (dialogModel != null)
                {
                    dialogModel.SetExceptionInfo(
                        exceptionInfo.ErrorCode,
                        localizedMessage,
                        details ?? string.Empty,
                        localizedSolution
                    );

                    var result = await _dialogService.ShowDialogAsync<ExceptionDialogModel>();
                    // 根据用户选择处理结果（重试或取消）
                    if (result == DialogResult.Ok)
                    {
                        // 用户选择重试，可以在这里添加重试逻辑
                    }
                    else
                    {
                        // 用户选择取消，可以在这里添加取消逻辑
                    }

                    return;
                }
            }
        }

        /// <summary>
        /// 记录异常日志
        /// </summary>
        private async Task LogExceptionAsync(Exception exception, string errorCode = null)
        {
            // 日志记录逻辑
            await Task.CompletedTask;
        }
    }
}