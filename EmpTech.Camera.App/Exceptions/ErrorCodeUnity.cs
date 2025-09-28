namespace EmpTech.Camera.App.Exceptions.IdCard;

public class ErrorCodeUnity
{
    public const string SystemError = "SystemError";

    #region 身份证

    public const string IdCardAgeLimitedError = "IdCard0001";
    public const string IdCardExpiredError = "IdCard0002";
    public const string IdCardNoDataError = "IdCard0003";

    #endregion

    #region 照片采集

    public const string TakePhotoLimitedError = "TakePhoto0001";

    #endregion
}