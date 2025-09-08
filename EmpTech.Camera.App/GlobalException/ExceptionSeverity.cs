namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 异常通知类型
    /// </summary>
    public enum ExceptionNotifyType
    {
        /// <summary>
        /// 用户可恢复的异常
        /// </summary>
        UserRecoverable,
        
        /// <summary>
        /// 需要管理员处理的异常
        /// </summary>
        AdminRequired,
        
        /// <summary>
        /// 系统不可用异常
        /// </summary>
        SystemUnavailable
    }
}