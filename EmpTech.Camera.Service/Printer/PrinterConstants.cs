using EmpTech.Camera.Service.Enums;

namespace EmpTech.Camera.Service.Printer;

public class PrinterConstants
{
    public const string A4MockKey = "A4Mock";
    public const string A4RealKey = "A4Real";
    
    public static string GetA4ServiceKey(PeripheralDeviceRuntime runtime)
        => runtime switch
        {
            PeripheralDeviceRuntime.Mock => A4MockKey,
            PeripheralDeviceRuntime.Real => A4RealKey,
            _ => throw new ArgumentOutOfRangeException(nameof(runtime))
        };
    
    public const string PhotoMockKey = "PhotoMock";
    public const string PhotoRealKey = "PhotoReal";
    
    public static string GetPhotoServiceKey(PeripheralDeviceRuntime runtime)
        => runtime switch
        {
            PeripheralDeviceRuntime.Mock => PhotoMockKey,
            PeripheralDeviceRuntime.Real => PhotoRealKey,
            _ => throw new ArgumentOutOfRangeException(nameof(runtime))
        };
    
    public const string EntrySlipMockKey = "EntrySlipMock";
    public const string EntrySlipRealKey = "EntrySlipReal";
    public static string GetEntrySlipServiceKey(PeripheralDeviceRuntime runtime)
        => runtime switch
        {
            PeripheralDeviceRuntime.Mock => EntrySlipMockKey,
            PeripheralDeviceRuntime.Real => EntrySlipRealKey,
            _ => throw new ArgumentOutOfRangeException(nameof(runtime))
        };
    
    
    // 命令常量
    public const string OpenCmd = "Open";
    public const string LayoutPrintCmd = "Layout";
    public const string StopCmd = "Stop";
    public const string DeviceName = "DEV_SlipPrinter";
    public const string EntrySlipDeviceName = "DEV_SlipPrinter";
    public const string PhotoDeviceName = "DEV_Printer";
}