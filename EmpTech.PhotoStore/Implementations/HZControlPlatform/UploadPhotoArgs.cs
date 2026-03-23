namespace EmpTech.PhotoStore.Implementations.HZControlPlatform;

/// <summary>
/// 户政管控平台 - 上传照片参数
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
}
