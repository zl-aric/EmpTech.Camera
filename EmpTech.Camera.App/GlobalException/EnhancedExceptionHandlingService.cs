using System;
using System.Threading.Tasks;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.ViewModels;
using EmpTech.Camera.Utils.Exceptions;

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
        
        public EnhancedExceptionHandlingService(
            INavigationService navigationService,
            IExceptionInfoService exceptionInfoService,
            ILocalizationService languageService)
        {
            _navigationService = navigationService;
            _exceptionInfoService = exceptionInfoService;
            _languageService = languageService;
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
        public async Task HandleExceptionAsync(Exception exception, string errorCode = EmpTechException.DefaultErrorCode)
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
            var localizedMessage = _languageService.GetString($"Error.{exceptionInfo.ErrorCode}") ?? exceptionInfo.Message;
            var localizedSolution = _languageService.GetString($"Solution.{exceptionInfo.ErrorCode}") ?? exceptionInfo.Solution;
            
            // 导航到异常通知页面
            _navigationService.NavigateTo<ExceptionNotifyViewModel>();
            
            // 等待一小段时间确保导航完成
            await Task.Delay(50);
            
            // 获取当前的ExceptionNotifyViewModel实例并设置异常信息
            if (_navigationService.CurrentViewModel is ExceptionNotifyViewModel viewModel)
            {
                viewModel.SetExceptionInfo(
                    localizedMessage,
                    exceptionInfo.ErrorCode,
                    localizedSolution,
                    details,
                    ExceptionNotifyType.UserRecoverable
                );
            }
        }
        
        /// <summary>
        /// 处理需要管理员处理的异常
        /// </summary>
        public async Task HandleAdminRequiredExceptionAsync(ExceptionInfo exceptionInfo, string details = null)
        {
            var localizedMessage = _languageService.GetString($"Error.{exceptionInfo.ErrorCode}") ?? exceptionInfo.Message;
            var localizedSolution = _languageService.GetString($"Solution.{exceptionInfo.ErrorCode}") ?? exceptionInfo.Solution;
            
            // 导航到异常通知页面
            _navigationService.NavigateTo<ExceptionNotifyViewModel>();
            
            // 等待一小段时间确保导航完成
            await Task.Delay(50);
            
            // 获取当前的ExceptionNotifyViewModel实例并设置异常信息
            if (_navigationService.CurrentViewModel is ExceptionNotifyViewModel viewModel)
            {
                viewModel.SetExceptionInfo(
                    localizedMessage,
                    exceptionInfo.ErrorCode,
                    localizedSolution,
                    details,
                    ExceptionNotifyType.AdminRequired
                );
            }
        }
        
        /// <summary>
        /// 处理系统不可用异常
        /// </summary>
        public async Task HandleSystemUnavailableExceptionAsync(ExceptionInfo exceptionInfo, string details = null)
        {
            var localizedMessage = _languageService.GetString($"Error.{exceptionInfo.ErrorCode}") ?? exceptionInfo.Message;
            var localizedSolution = _languageService.GetString($"Solution.{exceptionInfo.ErrorCode}") ?? exceptionInfo.Solution;
            
            // 导航到异常通知页面
            _navigationService.NavigateTo<ExceptionNotifyViewModel>();
            
            // 等待一小段时间确保导航完成
            await Task.Delay(50);
            
            // 获取当前的ExceptionNotifyViewModel实例并设置异常信息
            if (_navigationService.CurrentViewModel is ExceptionNotifyViewModel viewModel)
            {
                viewModel.SetExceptionInfo(
                    localizedMessage,
                    exceptionInfo.ErrorCode,
                    localizedSolution,
                    details,
                    ExceptionNotifyType.SystemUnavailable
                );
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