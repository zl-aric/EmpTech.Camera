namespace EmpTech.PhotoStore.Implementations.HuNanTemp;

/// <summary>
/// 湖南Temp质检平台照片上传参数
/// </summary>
public class UploadPhotoArgs
{
    /// <summary>
    /// 身份证号码
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string IdCardName { get; set; }

    /// <summary>
    /// 照片路径（制证照片）
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 原始照片路径
    /// </summary>
    public string OrigPhotoPath { get; set; }

    /// <summary>
    /// 母片路径（优先使用，若为空则使用原始照片）
    /// </summary>
    public string PhotoMPPath { get; set; }

    /// <summary>
    /// 照片类型
    /// </summary>
    public string PhotoType { get; set; }
}
