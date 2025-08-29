namespace EmpTech.Camera.Service.IDCard;

/// <summary>
/// 身份证读取服务相关常量定义
/// </summary>
public static class IdCardConstants
{
    #region 命令常量
    
    /// <summary>
    /// 打开身份证读卡器命令
    /// </summary>
    public const string OpenCmd = "Open";
    
    /// <summary>
    /// 关闭身份证读卡器命令
    /// </summary>
    public const string CloseCmd = "Close";
    
    /// <summary>
    /// 读取身份证信息命令
    /// </summary>
    public const string ReadCmd = "Read";
    
    /// <summary>
    /// 停止身份证读取命令
    /// </summary>
    public const string StopCmd = "Stop";
    
    /// <summary>
    /// 身份证读卡器设备名称
    /// </summary>
    public const string DeviceName = "Dev_IDCard";
    
    #endregion
    
    #region 错误消息常量
    
    /// <summary>
    /// 身份证读取内容格式错误消息
    /// </summary>
    public const string ContentFormatError = "The content read by the IDCardReader does not meet the requirements";
    
    /// <summary>
    /// DIS系统错误消息模板
    /// </summary>
    public const string DisErrorTemplate = "dis error: {0}";
    
    #endregion
    
    #region 日志消息常量
    
    /// <summary>
    /// 身份证读取器操作超时日志模板
    /// </summary>
    public const string OperationTimeoutLogTemplate = "IdCardReader {0} operation timed out";
    
    /// <summary>
    /// 身份证读取器操作异常日志模板
    /// </summary>
    public const string OperationExceptionLogTemplate = "IdCardReader {0} operation exception";
    
    /// <summary>
    /// 忽略响应码日志模板
    /// </summary>
    public const string IgnoreResponseLogTemplate = "ignoring response.{0}";
    
    #endregion
}