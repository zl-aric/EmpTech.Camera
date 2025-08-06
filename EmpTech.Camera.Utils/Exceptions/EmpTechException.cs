namespace EmpTech.Camera.Utils.Exceptions
{
    /// <summary>
    /// EmpTech 通用业务异常（必须包含错误码）
    /// </summary>
    public class EmpTechException : Exception
    {
        /// <summary>
        /// 默认错误码（未知错误）
        /// </summary>
        public const string DefaultErrorCode = "E0000";

        /// <summary>
        /// 创建一个带默认错误码的异常
        /// </summary>
        public EmpTechException() : this("EmpTech operation failed", DefaultErrorCode)
        {
        }

        /// <summary>
        /// 创建一个带自定义消息和错误码的异常
        /// </summary>
        /// <param name="message">异常消息</param>
        /// <param name="errorCode">业务错误码</param>
        public EmpTechException(string message, string errorCode = DefaultErrorCode) : base(message)
        {
            ErrorCode = errorCode;
        }

        /// <summary>
        /// 创建一个带自定义消息、错误码和内层异常的异常
        /// </summary>
        /// <param name="message">异常消息</param>
        /// <param name="errorCode">业务错误码</param>
        /// <param name="innerException">内部异常</param>
        public EmpTechException(string message, string errorCode, Exception innerException) 
            : base(message, innerException)
        {
            ErrorCode = errorCode;
        }
        
        /// <summary>
        /// 业务错误码（不可为null）
        /// </summary>
        public string ErrorCode { get; }
        
        /// <summary>
        /// 重写ToString()包含错误码信息
        /// </summary>
        public override string ToString()
        {
            return $"[{ErrorCode}] {base.ToString()}";
        }
    }
}