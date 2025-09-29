using EmpTech.Camera.Service.Enums;

namespace EmpTech.Camera.Service.PhotoCapture;

/// <summary>
/// 照相服务相关常量定义
/// </summary>
public static class PhotoCaptureConstants
{
    public const string MockKey = "PhotoMock";
    public const string RealKey = "PhotoReal";

    public static string GetServiceKey(PeripheralDeviceRuntime runtime)
        => runtime switch
        {
            PeripheralDeviceRuntime.Mock => MockKey,
            PeripheralDeviceRuntime.Real => RealKey,
            _ => throw new ArgumentOutOfRangeException(nameof(runtime))
        };

    // 命令常量
    public const string InitCmd = "init";
    public const string OpenCmd = "Open";
    public const string StartCaptureCmd = "Start";
    public const string StopCmd = "Stop";
    public const string TakePhotoCmd = "TakeCandidPhoto";
    public const string DeviceName = "TRSRT_PhotoCapturer";

    // 通知类型常量
    public const string NotifyStartFinished = "NotifyStartFinished";
    public const string NotifyCaptureReady = "NotifyCaptureReady";
    public const string NotifyButtonStatus = "NotifyButtonStatus";
    public const string NotifyMessage = "NotifyMessage";
    public const string NotifyCameraClosed = "NotifyCameraClosed";
    public const string CaptureFinish = "CaptureFinish";
}