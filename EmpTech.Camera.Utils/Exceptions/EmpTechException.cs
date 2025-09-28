namespace EmpTech.Camera.Utils.Exceptions
{
    /// <summary>
    /// EmpTech 通用业务异常（必须包含错误码）
    /// </summary>
    public abstract class EmpTechException : Exception
    {
        /// <summary>
        /// 是否可以重试
        /// </summary>
        public bool RetryEnabled { get; }

        /// <summary>
        /// 业务错误码（不可为null）
        /// </summary>
        public string ErrorCode { get; }

        /// <summary>
        /// 默认错误码（未知错误）
        /// </summary>
        public const string DefaultErrorCode = "E0000";

        /// <summary>
        /// 创建一个带自定义消息、错误码和内层异常的异常
        /// </summary>
        /// <param name="message">异常消息</param>
        /// <param name="errorCode">业务错误码</param>
        /// <param name="innerException">内部异常</param>
        /// <param name="retryEnabled">该类型错误是否可以重试</param>
        public EmpTechException(
            string errorCode,
            bool retryEnabled = false,
            string? message = null,
            Exception? innerException = null)
            : base(message, innerException)
        {
            ErrorCode = errorCode;
            RetryEnabled = retryEnabled;
        }


        /// <summary>
        /// 重写ToString()包含错误码信息
        /// </summary>
        public override string ToString()
        {
            return $"[{ErrorCode}] [{RetryEnabled}] {base.ToString()}";
        }
    }
}