namespace EmpTech.PhotoStore.Implementations.HXUpload;

/// <summary>
/// 航信大集中系统上传参数
/// </summary>
public class UploadPhotoArgs
{
    /// <summary>
    /// 照片文件路径
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 母片文件路径
    /// </summary>
    public string MPPath { get; set; }

    /// <summary>
    /// 流水号
    /// </summary>
    public string SerialNumber { get; set; }

    /// <summary>
    /// 身份证号
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 护照号
    /// </summary>
    public string PassportNo { get; set; }

    /// <summary>
    /// 照片类型
    /// </summary>
    public string PhotoType { get; set; }
}
