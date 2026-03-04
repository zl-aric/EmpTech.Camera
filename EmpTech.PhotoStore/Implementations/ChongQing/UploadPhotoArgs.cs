namespace EmpTech.PhotoStore.Implementations.ChongQing;

public class UploadPhotoArgs
{
    /// <summary>
    /// 身份证号码
    /// </summary>
    public string IdCardNo { get; set; }
    
    /// <summary>
    /// 护照号码
    /// </summary>
    public string PassportNo { get; set; }

    /// <summary>
    /// 照片路径
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 照片类型
    /// </summary>
    public string PhotoType { get; set; }
}