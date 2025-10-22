using EmpTech.Core.Option;
using System.Runtime.InteropServices;

namespace EmpTech.Camera.App.Settings.DisWebSocket;

public class DisWebSocketExtenOption : BaseOption<DisWebSocketExtenOption>
{
    /// <summary>
    /// DIS服务名称
    /// </summary>
    public string DisAppName { get; set; }

    /// <summary>
    /// 重启DIS的延迟(毫秒)
    /// </summary>
    public int RestartDelayMs { get; set; }

    public DisWebSocketExtenOption()
    {
        DisAppName = RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
            ? @"/opt/Emperor/bin/EmpDIS/start.local"
            : @"D:\EmpDIS_ToZhangLong\bin\EmpDIS.exe";

        RestartDelayMs = 5000;
    }
}