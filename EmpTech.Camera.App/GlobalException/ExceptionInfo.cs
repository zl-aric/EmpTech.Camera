namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 异常信息模型
    /// </summary>
    public class ExceptionInfo
    {
        /// <summary>
        /// 错误码
        /// </summary>
        public string ErrorCode { get; set; }
        
        /// <summary>
        /// 默认错误消息
        /// </summary>
        public string Message { get; set; }
        
        /// <summary>
        /// 解决方案描述
        /// </summary>
        public string Solution { get; set; }
        
        /// <summary>
        /// 异常通知类型
        /// </summary>
        public ExceptionNotifyType Severity { get; set; }
        
        /// <summary>
        /// 是否需要管理员权限处理
        /// </summary>
        public bool RequireAdmin => Severity == ExceptionNotifyType.AdminRequired || Severity == ExceptionNotifyType.SystemUnavailable;
        
        /// <summary>
        /// 用户是否可自行处理
        /// </summary>
        public bool UserRecoverable => Severity == ExceptionNotifyType.UserRecoverable;
    }
}