namespace EmpTech.PhotoStore.Implementations.WuXi;

/// <summary>
/// 无锡大屏照片上传 - 上传照片参数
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
    /// 业务流水号/照片编码
    /// </summary>
    public string SerialNumber { get; set; }
}
