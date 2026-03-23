namespace EmpTech.PhotoStore.Implementations.QingDaoOld;

/// <summary>
/// 青岛统一照片库旧版上传参数
/// </summary>
public class UploadPhotoArgs
{
    /// <summary>
    /// 照片文件路径
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 身份证号
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 照片用途类型（purpose_type）
    /// </summary>
    public int PurposeType { get; set; }
}
