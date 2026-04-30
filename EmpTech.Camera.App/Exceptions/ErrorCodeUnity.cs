namespace EmpTech.Camera.App.Exceptions;

public class ErrorCodeUnity
{
    public const string SystemError = "SystemError";
    public const string TakePhotoFailed = "TakePhotoFailed";

    #region 身份证

    public const string IdCardAgeLimitedError = "IdCard0001";
    public const string IdCardExpiredError = "IdCard0002";
    public const string IdCardNoDataError = "IdCard0003";

    #endregion

    #region OCR

    public const string OCRNoDataError = "OCR0001";

    #endregion

    #region 照片采集

    public const string TakePhotoLimitedError = "TakePhoto0001";

    #endregion

    #region 照片上传

    public const string PhotoUploadFailedError = "Upload0001";

    #endregion
}