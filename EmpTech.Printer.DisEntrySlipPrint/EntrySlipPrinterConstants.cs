using EmpTech.Core.Enums;

namespace EmpTech.Printer.DisEntrySlipPrint
{
    public static class EntrySlipPrinterConstants
    {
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
        public const string HealthCheckCmd = "HealthCheck";
    }
}