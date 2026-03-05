namespace EmpTech.PhotoStore.Implementations.FTP;

/// <summary>
/// 
/// </summary>
public class UploadPhotoArgs
{
    /// <summary>
    /// 身份证号码
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 护照编号
    /// </summary>
    public string PassportNo { get; set; }

    /// <summary>
    /// 照片路径
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 流水号
    /// </summary>
    public string SerialNumber { get; set; }

    /// <summary>
    /// 母片路径
    /// </summary>
    public string OrigPhotoPath { get; set; }
}