using EmpTech.Core.Enums;

namespace EmpTech.Printer.DisA4Print
{
    public static class A4PrinterConstants
    {
        public const string OpenCmd = "Open";
        public const string LayoutPrintCmd = "Layout";
        public const string StopCmd = "Stop";
        public const string DeviceName = "DEV_A4Printer";

        public const string A4MockKey = "A4Mock";
        public const string A4RealKey = "A4Real";

        public static string GetA4ServiceKey(PeripheralDeviceRuntime runtime)
            => runtime switch
            {
                PeripheralDeviceRuntime.Mock => A4MockKey,
                PeripheralDeviceRuntime.Real => A4RealKey,
                _ => throw new ArgumentOutOfRangeException(nameof(runtime))
            };
    }
}