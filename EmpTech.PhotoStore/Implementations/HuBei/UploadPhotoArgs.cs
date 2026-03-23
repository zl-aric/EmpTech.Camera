namespace EmpTech.PhotoStore.Implementations.HuBei;

/// <summary>
/// 湖北天创照片检测 - 上传照片参数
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
}
