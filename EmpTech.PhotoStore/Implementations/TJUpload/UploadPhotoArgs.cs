namespace EmpTech.PhotoStore.Implementations.TJUpload;

/// <summary>
/// 天健上传接口 - 上传照片参数
/// </summary>
public class UploadPhotoArgs
{
    /// <summary>
    /// 照片路径
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 身份证号
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 照片编号/流水号
    /// </summary>
    public string SerialNumber { get; set; }
}
