namespace EmpTech.PhotoStore.Implementations.ChongQingNew;

public class UploadPhotoArgs
{
    /// <summary>
    /// 身份证号码
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 护照号码
    /// </summary>
    public string PassportNo { get; set; }

    /// <summary>
    /// 照片路径
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 原始照片
    /// </summary>
    public string OriginalPhotoPath { get; set; }

    /// <summary>
    /// 照片类型
    /// </summary>
    public string PhotoType { get; set; }
}

public enum DetectResult
{
    Detecting = 0,
    OK = 1,
    NG = 2
}

public class InspectorResult
{
    public string PhotoReceiveNumber { get; set; } = "";
    public string PhotoReceivePath { get; set; } = "";
    public DetectResult DetectResult { get; set; } = DetectResult.Detecting;
    public string Message { get; set; } = "";
    public bool UsePltCode { get; set; } = false;
    public bool UsePltPhoto { get; set; } = false;
    public string errPhoto { get; set; } = "";
    public string compositePhoto { get; set; } = "";
}