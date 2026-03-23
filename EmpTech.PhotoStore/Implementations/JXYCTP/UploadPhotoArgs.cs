namespace EmpTech.PhotoStore.Implementations.JXYCTP;

/// <summary>
/// 江西一窗通拍上传参数
/// Photo_PhotoPath 中逗号分隔4个路径：出入境照片,身份证照片,交管照片,母片
/// Photo_PrintPhotoPath 逗号分隔：isHX,isHZ,isJG（"0"/"1"）
/// </summary>
public class UploadPhotoArgs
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
    /// 护照号（外国人时使用）
    /// </summary>
    public string PassportNumber { get; set; }

    /// <summary>
    /// 证件背面图像类型标识（inputhz=护照 inputga=港澳通行证）
    /// </summary>
    public string IdCardBackImage { get; set; }

    /// <summary>
    /// 国家代码（默认 CHN）
    /// </summary>
    public string CountryCode { get; set; } = "CHN";

    /// <summary>
    /// 国家名称（默认 中国）
    /// </summary>
    public string CountryName { get; set; } = "中国";

    /// <summary>
    /// 照片路径，逗号分隔：出入境,身份证,交管,母片
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 上传类型，逗号分隔：isHX,isHZ,isJG（"1"表示需要上传）
    /// </summary>
    public string PhotoUploadTypes { get; set; }

    /// <summary>
    /// 拍摄时间（为空则使用当前时间）
    /// </summary>
    public DateTime? SendTime { get; set; }
}
