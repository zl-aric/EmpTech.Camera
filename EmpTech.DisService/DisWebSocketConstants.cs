namespace EmpTech.DisService;

/// <summary>
/// DIS WebSocket 相关常量定义
/// </summary>
public static class DisWebSocketConstants
{
    //1分钟超时时间
    public const int DisWebSocketOutTime = 600000;

    public const string DisWebSocketTimeOutError = "DIS0001";

    public const string DisWebSocketResponseFormatError = "DIS0002";

    public const string DisUnConnectableError = "DIS0003";

    public const string DisWebSocketInnerError = "DIS9999";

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