using EmpTech.Core.Enums;

namespace EmpTech.ManualCheck.ChengDu
{
    public class ManualCheckConstants
    {
        public const string UploadFailedErrorCode = "MC0001";
        public const string UploadResponseFormatErrorCode = "MC0002";
        public const string UploadResponseErrorCode = "MC0003";
        public const string UploadResponseMissingFileIdErrorCode = "MC0004";

        public const string QueryFailedErrorCode = "MC0010";
        public const string QueryTimeoutErrorCode = "MC0011";
        public const string UnknownErrorCode = "MCUnKown";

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
