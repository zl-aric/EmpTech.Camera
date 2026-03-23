namespace EmpTech.PhotoStore.Implementations.WuXiDrive;

/// <summary>
/// 无锡驾驶证上传参数
/// </summary>
public class UploadPhotoArgs
{
    /// <summary>
    /// 照片文件路径
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 身份证号
    /// </summary>
    public string IdCardNo { get; set; }
}
