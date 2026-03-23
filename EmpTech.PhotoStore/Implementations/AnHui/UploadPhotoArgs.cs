namespace EmpTech.PhotoStore.Implementations.AnHui;

/// <summary>
/// 
/// </summary>
public class UploadPhotoArgs
{
    /// <summary>
    /// 文件路径
    /// </summary>
    public string FilePath { get; set; }

    /// <summary>
    /// base64格式的文件内容
    /// </summary>
    public string Base64Content { get; set; }
    
    /// <summary>
    /// 身份证号码
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; set; }
}