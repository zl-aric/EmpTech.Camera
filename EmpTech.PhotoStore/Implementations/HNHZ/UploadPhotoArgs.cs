namespace EmpTech.PhotoStore.Implementations.HNHZ;

/// <summary>
/// 海南户政照片检测平台 - 上传照片参数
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
    /// 姓名
    /// </summary>
    public string IdCardName { get; set; }

    /// <summary>
    /// 照片类型
    /// </summary>
    public string PhotoType { get; set; }
}
