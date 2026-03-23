namespace EmpTech.PhotoStore.Implementations.HeBei;

/// <summary>
/// 河北出入境照片上传参数
/// </summary>
public class UploadPhotoArgs
{
    /// <summary>
    /// 身份证号
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 照片文件路径
    /// </summary>
    public string PhotoPath { get; set; }
}
