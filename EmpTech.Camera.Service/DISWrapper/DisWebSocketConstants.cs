namespace EmpTech.Camera.Service.DISWrapper;

/// <summary>
/// DIS WebSocket 相关常量定义
/// </summary>
public static class DisWebSocketConstants
{
    #region 连接配置
    
    /// <summary>
    /// 默认WebSocket连接URL配置键名
    /// </summary>
    public const string ConnectionUrlConfigKey = "DisWebSocket:Url";
    
    /// <summary>
    /// 默认WebSocket连接URL（当配置不可用时的备用值）
    /// </summary>
    public const string DefaultConnectionUrl = "ws://127.0.0.1:16001/dis/perso";
    
    #endregion
    
    #region 缓冲区和性能设置
    
    /// <summary>
    /// WebSocket接收缓冲区大小（1MB）
    /// </summary>
    public const int ReceiveBufferSize = 1024 * 1024;
    
    /// <summary>
    /// 连接重试延迟时间（毫秒）
    /// </summary>
    public const int RetryDelayMs = 1000;
    
    /// <summary>
    /// 超时时间安全边距（毫秒）
    /// </summary>
    public const int TimeoutMarginMs = 1000;
    
    #endregion
    
    #region 默认值常量
    
    /// <summary>
    /// 默认工位号
    /// </summary>
    public const string DefaultPositionIndex = "00";
    
    /// <summary>
    /// 默认测试用例（空字符串表示非测试模式）
    /// </summary>
    public const string DefaultTestCase = "";
    
    /// <summary>
    /// 同步队列模式标识
    /// </summary>
    public const string SyncMode = "0";
    
    /// <summary>
    /// 异步并发模式标识
    /// </summary>
    public const string AsyncMode = "1";
    
    #endregion
}