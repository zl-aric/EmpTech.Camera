using EmpTech.Camera.Service.Enums;

namespace EmpTech.Camera.Service.OCR;

public static class OCRConstants
{
    public const string MockKey = "OCRMock";
    public const string RealKey = "OCRReal";
    public static string GetServiceKey(PeripheralDeviceRuntime runtime)
        => runtime switch
        {
            PeripheralDeviceRuntime.Mock => MockKey,
            PeripheralDeviceRuntime.Real => RealKey,
            _ => throw new ArgumentOutOfRangeException(nameof(runtime))
        };
    
    // 命令常量
    public const string OpenCmd = "Open";
    public const string ReadCmd = "Read";
    public const string StopCmd = "Stop";
    public const string DeviceName = "DEV_Passport";
}