namespace EmpTech.PhotoStore.Implementations.GD;

/// <summary>
/// 广东雄帝照片上传参数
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
    /// 照片文件路径
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 照片类型
    /// </summary>
    public string PhotoType { get; set; }
}
