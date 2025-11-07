using EmpTech.Core.Enums;

namespace EmpTech.ManualCheck.ChengDu
{
    public class ManualCheckConstants
    {
        public const string ManualCheckMockKey = "ManualCheckMock";
        public const string ManualCheckRealKey = "ManualCheckReal";

        public static string GetServiceKey(PeripheralDeviceRuntime runtime)
            => runtime switch
            {
                PeripheralDeviceRuntime.Mock => ManualCheckMockKey,
                PeripheralDeviceRuntime.Real => ManualCheckRealKey,
                _ => throw new ArgumentOutOfRangeException(nameof(runtime))
            };
    }
}
