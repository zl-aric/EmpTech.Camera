using EmpTech.Camera.Service.Enums;

namespace EmpTech.Camera.Service.IDCard;

/// <summary>
/// 身份证读取服务相关常量定义
/// </summary>
public static class IdCardConstants
{
    public const string MockKey = "IdCardMock";
    public const string RealKey = "IdCardReal";

    public static string GetServiceKey(PeripheralDeviceRuntime runtime)
        => runtime switch
        {
            PeripheralDeviceRuntime.Mock => MockKey,
            PeripheralDeviceRuntime.Real => RealKey,
            _ => throw new ArgumentOutOfRangeException(nameof(runtime))
        };
    
    // 命令常量
    public const string OpenCmd = "Open";
    public const string CloseCmd = "Close";
    public const string ReadCmd = "Read";
    public const string StopCmd = "Stop";
    public const string DeviceName = "Dev_IDCard";
}