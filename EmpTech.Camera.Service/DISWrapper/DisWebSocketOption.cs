using System.Runtime.InteropServices;
using EmpTech.Camera.Utils;
using EmpTech.Core;

namespace EmpTech.Camera.Service.DISWrapper;

public class DisWebSocketOption : BaseOption<DisWebSocketOption>
{
    /// <summary>
    /// DIS服务名称
    /// </summary>
    public string DisAppName { get; set; }

    /// <summary>
    /// Dis地址
    /// </summary>
    public string DisAddress { get; set; }

    /// <summary>
    /// 重启DIS的延迟(毫秒)
    /// </summary>
    public int RestartDelayMs { get; set; }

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
        this.DisAppName = RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
            ? @"/opt/Emperor/bin/EmpDIS/start.local"
            : @"D:\EmpDIS_ToZhangLong\bin\EmpDIS.exe";

        this.DisAddress = @"ws://127.0.0.1:16001/dis/perso";
        this.BufferSize = 1;
        this.RetryDelayMs = 1000;
        this.TimeoutMarginMs = 1000;
        this.RestartDelayMs = 5000;
    }
}