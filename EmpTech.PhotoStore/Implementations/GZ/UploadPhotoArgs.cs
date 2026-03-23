namespace EmpTech.PhotoStore.Implementations.GZ;

/// <summary>
/// 广州雄帝天健上传参数
/// </summary>
public class UploadPhotoArgs
{
    /// <summary>
    /// 身份证号
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 照片序列号
    /// </summary>
    public string SerialNumber { get; set; }

    /// <summary>
    /// 护照号
    /// </summary>
    public string PassportNumber { get; set; }

    /// <summary>
    /// 照片文件路径
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 照片类型
    /// </summary>
    public string PhotoType { get; set; }
}
