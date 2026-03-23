namespace EmpTech.PhotoStore.Implementations.ZhengZhou;

/// <summary>
/// 郑州出入境 - 上传照片参数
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

/// <summary>
/// 郑州出入境 - 上传换证信息参数
/// </summary>
public class UploadHCInfoArgs
{
    /// <summary>
    /// 身份证号
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string IdCardName { get; set; }

    /// <summary>
    /// 申请号（照片类型字段复用）
    /// </summary>
    public string SerialNumber { get; set; }
}
