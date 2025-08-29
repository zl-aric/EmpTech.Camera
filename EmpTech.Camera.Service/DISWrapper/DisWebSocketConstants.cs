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
    
    #region 错误消息
    
    /// <summary>
    /// 序列号未找到错误消息模板
    /// </summary>
    public const string SeqNotFoundErrorTemplate = "No message queue found for Seq: {0}";
    
    /// <summary>
    /// WebSocket连接失败错误消息
    /// </summary>
    public const string ConnectionFailedError = "WebSocket connection failed";
    
    /// <summary>
    /// WebSocket发送错误消息
    /// </summary>
    public const string SendErrorMessage = "WebSocket send error";
    
    /// <summary>
    /// WebSocket接收错误消息
    /// </summary>
    public const string ReceiveErrorMessage = "WebSocket receive error";
    
    /// <summary>
    /// 断开连接错误消息
    /// </summary>
    public const string DisconnectErrorMessage = "Disconnect error";
    
    #endregion
    
    #region 日志消息
    
    /// <summary>
    /// 连接成功日志消息模板
    /// </summary>
    public const string ConnectedLogTemplate = "Connected to {0}";
    
    /// <summary>
    /// 接收消息日志模板
    /// </summary>
    public const string ReceivedMessageLogTemplate = "Received message: {0}";
    
    /// <summary>
    /// 发送消息日志模板
    /// </summary>
    public const string SentMessageLogTemplate = "Sent message with Seq: {0}";
    
    /// <summary>
    /// WebSocket断开连接日志消息
    /// </summary>
    public const string DisconnectedLogMessage = "WebSocket disconnected";
    
    /// <summary>
    /// 接收操作取消日志消息
    /// </summary>
    public const string ReceiveCancelledLogMessage = "Receive operation canceled";
    
    /// <summary>
    /// 连接过早关闭日志消息
    /// </summary>
    public const string ConnectionClosedPrematurely = "Connection closed prematurely";
    
    /// <summary>
    /// 获取下一条消息失败日志模板
    /// </summary>
    public const string GetNextMessageFailedTemplate = "Failed to get next message for Seq: {0}";
    
    #endregion
    
    #region WebSocket关闭状态
    
    /// <summary>
    /// 服务器关闭连接的原因
    /// </summary>
    public const string ClosedByServer = "Closed by server";
    
    /// <summary>
    /// 客户端关闭连接的原因
    /// </summary>
    public const string ClosedByClient = "Client closed";
    
    #endregion
}