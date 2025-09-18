using System;
using System.Threading.Tasks;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 增强型异常处理服务接口
    /// </summary>
    public interface IEnhancedExceptionHandlingService
    {
        /// <summary>
        /// 处理业务异常
        /// </summary>
        void HandleExceptionAsync(EmpTechException exception);
        
        /// <summary>
        /// 处理一般异常
        /// </summary>
        void HandleExceptionAsync(Exception exception, string errorCode = EmpTechException.DefaultErrorCode);
        
        /// <summary>
        /// 处理用户可恢复的异常
        /// </summary>
        void HandleUserRecoverableExceptionAsync(ExceptionInfo exceptionInfo, string details = null);
        
        /// <summary>
        /// 处理需要管理员处理的异常
        /// </summary>
        void HandleAdminRequiredExceptionAsync(ExceptionInfo exceptionInfo, string details = null);
        
        /// <summary>
        /// 处理系统不可用异常
        /// </summary>
        void HandleSystemUnavailableExceptionAsync(ExceptionInfo exceptionInfo, string details = null);
    }
}