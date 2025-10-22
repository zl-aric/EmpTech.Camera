using EmpTech.Core.Option;
using System.Runtime.InteropServices;

namespace EmpTech.DisService;
public class DisWebSocketOption : BaseOption<DisWebSocketOption>
{
    /// <summary>
    /// Dis地址
    /// </summary>
    public string DisAddress { get; set; }

    /// <summary>
    /// 缓冲区大小
    /// </summary>
    public int BufferSize { get; set; }

    /// <summary>
    /// 连接重试延迟时间（毫秒）
    /// </summary>
    public int RetryDelayMs { get; set; }

    /// <summary>
    /// 超时时间安全边距(毫秒)
    /// </summary>
    public int TimeoutMarginMs { get; set; }

    public DisWebSocketOption()
    {
        this.DisAddress = @"ws://127.0.0.1:16001/dis/perso";
        this.BufferSize = 1;
        this.RetryDelayMs = 1000;
        this.TimeoutMarginMs = 1000;
    }
}