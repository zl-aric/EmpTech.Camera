using EmpTech.Core.Enums;

namespace EmpTech.DisIOControl
{
    public static class IOControlConstants
    {
        public const string MockKey = "IOControlMock";
        public const string RealKey = "IOControlReal";
        public static string GetServiceKey(PeripheralDeviceRuntime runtime)
            => runtime switch
            {
                PeripheralDeviceRuntime.Mock => MockKey,
                PeripheralDeviceRuntime.Real => RealKey,
                _ => throw new ArgumentOutOfRangeException(nameof(runtime))
            };
        // 命令常量
        public const string OpenCmd = "Open";
        public const string OpLedCmd = "OpLed";
        public const string GetLedCmd = "GetLed";
        public const string IncreaseBrightnessCmd = "IncreaseBrightness";
        public const string DecreaseBrightnessCmd = "DecreaseBrightness";

        public const string DeviceName = "DEV_IOControl";
    }
}
