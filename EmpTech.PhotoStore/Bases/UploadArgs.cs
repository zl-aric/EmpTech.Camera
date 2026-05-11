namespace EmpTech.PhotoStore.Bases;

public class UploadArgs
{
    /// <summary>
    /// 证件号
    /// </summary>
    public required string DocumentNo { get; set; }

    /// <summary>
    /// 照片类型
    /// </summary>
    public required string PhotoType { get; set; }

    /// <summary>
    /// 原始照片路径
    /// </summary>
    public string? OrigPhotoPath { get; set; }

    /// <summary>
    /// 裁切后的照片路径
    /// </summary>
    public string? PhotoPath { get; set; }

    /// <summary>
    /// 母片路径
    /// </summary>
    public string? MasterPhotoPath { get; set; }

    /// <summary>
    /// 序列号
    /// </summary>
    public string? SerialNumber { get; set; }

    /// <summary>
    /// 设备信息
    /// </summary>
    public string? DeviceID { get; set; }

    #region 身份证信息

    /// <summary>
    /// 身份证姓名
    /// </summary>
    public string? IdCardName { get; set; }

    /// <summary>
    /// 身份证性别
    /// </summary>
    public int? IdCardSex { get; set; }

    /// <summary>
    /// 身份证出生日期
    /// </summary>
    public string? IdCardBirth { get; set; }

    /// <summary>
    /// 身份证民族
    /// </summary>
    public string? IdCardNation { get; set; }

    /// <summary>
    /// 身份证地址
    /// </summary>
    public string? IdCardAddress { get; set; }


    /// <summary>
    /// 身份证签发日期
    /// </summary>
    public string? IdCardSignDate { get; set; }

    /// <summary>
    /// 身份证有效期开始日期
    /// </summary>
    public string? IdCardValidStart { get; set; }

    /// <summary>
    /// 身份证有效期结束日期
    /// </summary>
    public string? IdCardValidEnd { get; set; }

    /// <summary>
    /// 身份证头像图片
    /// </summary>
    public string? IdCardHeadImage { get; set; }

    /// <summary>
    /// 身份证正面图片
    /// </summary>
    public string? IdCardFrontImage { get; set; }

    /// <summary>
    /// 身份证背面图片
    /// </summary>
    public string? IdCardBackImage { get; set; }

    #endregion
    
    /// <summary>
    /// 额外的字段
    /// </summary>
    public Dictionary<string, string> Extends { get; set; } = new Dictionary<string, string>();
}