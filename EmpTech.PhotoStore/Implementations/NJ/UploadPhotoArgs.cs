namespace EmpTech.PhotoStore.Implementations.NJ;

/// <summary>
/// 南京统一照片上传平台 - 上传照片参数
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
}
