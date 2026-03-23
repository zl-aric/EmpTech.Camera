namespace EmpTech.PhotoStore.Implementations.HTTPUpload;

/// <summary>
/// 通用 HTTP 上传参数
/// </summary>
public class UploadPhotoArgs
{
    /// <summary>
    /// 身份证号
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string IdCardName { get; set; }

    /// <summary>
    /// 护照号
    /// </summary>
    public string PassportNumber { get; set; }

    /// <summary>
    /// 照片序列号
    /// </summary>
    public string SerialNumber { get; set; }

    /// <summary>
    /// 照片类型
    /// </summary>
    public string PhotoType { get; set; }

    /// <summary>
    /// 裁切照片路径
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 原图路径
    /// </summary>
    public string OrigPhotoPath { get; set; }

    /// <summary>
    /// 母片路径（HasMp==1 时使用）
    /// </summary>
    public string MpPath { get; set; }
}
