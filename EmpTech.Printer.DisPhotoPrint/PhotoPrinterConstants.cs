using EmpTech.Core.Enums;

namespace EmpTech.Printer.DisPhotoPrint
{
    public static class PhotoPrinterConstants
    {
        public const string PhotoMockKey = "PhotoMock";
        public const string PhotoRealKey = "PhotoReal";

        public static string GetPhotoServiceKey(PeripheralDeviceRuntime runtime)
            => runtime switch
            {
                PeripheralDeviceRuntime.Mock => PhotoMockKey,
                PeripheralDeviceRuntime.Real => PhotoRealKey,
                _ => throw new ArgumentOutOfRangeException(nameof(runtime))
            };

        // 命令常量
        public const string OpenCmd = "Open";
        public const string LayoutPrintCmd = "Layout";
        public const string StopCmd = "Stop";
        public const string DeviceName = "DEV_Printer";
    }
}
