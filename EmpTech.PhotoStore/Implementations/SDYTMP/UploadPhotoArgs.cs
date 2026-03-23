namespace EmpTech.PhotoStore.Implementations.SDYTMP;

/// <summary>
/// 山东一体化母片上传 - 上传照片参数
/// </summary>
public class UploadPhotoArgs
{
    /// <summary>
    /// 母片路径（mp 字段）
    /// </summary>
    public string PhotoMPPath { get; set; }

    /// <summary>
    /// 裁剪照片路径（cropbase64 字段）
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
    /// 照片类型（1=户政，2=出入境，3=交管）
    /// </summary>
    public int CropType { get; set; }
}
