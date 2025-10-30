using EmpTech.Core.Enums;

namespace EmpTech.HXWebService;

public class HXWebServiceConstants
{
    public const string MockKey = "HXWebServiceMock";
    public const string RealKey = "HXWebServiceReal";

    public static string GetServiceKey(PeripheralDeviceRuntime runtime)
        => runtime switch
        {
            PeripheralDeviceRuntime.Mock => MockKey,
            PeripheralDeviceRuntime.Real => RealKey,
            _ => throw new ArgumentOutOfRangeException(nameof(runtime))
        };
}