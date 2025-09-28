using EmpTech.Camera.Service.Enums;

namespace EmpTech.Camera.Service.IDCard;

public class IdCardEntity
{
    /// <summary>
    /// 身份证号码
    /// </summary>
    public required string No { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// 性别
    /// </summary>
    public required SexType Sex { get; set; }

    /// <summary>
    /// 名族
    /// </summary>
    public required string Nation { get; set; }

    // /// <summary>
    // /// 名族编码
    // /// </summary>
    // public required string NationCode { get; set; }

    public required string Address { get; set; }

    public DateTime? IssueDate { get; set; }

    /// <summary>
    /// 头像照片路径
    /// </summary>
    public string? HeadImagePath { get; set; }

    /// <summary>
    /// 正面照片路径
    /// </summary>
    public string? FrontPhotoPath { get; set; }

    /// <summary>
    /// 反面照片路径
    /// </summary>
    public string? BackPhotoPath { get; set; }

    /// <summary>
    /// 有效期
    /// </summary>
    public required string ExpiryDate { get; set; }

    /// <summary>
    /// 有效期-开始日期
    /// </summary>
    public DateTime? BeginExpireData
    {
        get
        {
            if (string.IsNullOrWhiteSpace(this.ExpiryDate))
                return null;
            else
            {
                var item = this.ExpiryDate.Split('-')[0];
                if (DateTime.TryParse(item, out var dt))
                    return dt;
                else
                    return null;
            }
        }
    }

    /// <summary>
    /// 有效期-结束日期
    /// </summary>
    public DateTime? EndExpireData
    {
        get
        {
            if (string.IsNullOrWhiteSpace(this.ExpiryDate))
                return null;
            else
            {
                var item = this.ExpiryDate.Split('-')[1];
                if (DateTime.TryParse(item, out var dt))
                    return dt;
                else
                    return null;
            }
        }
    }

    /// <summary>
    /// 出生日期
    /// </summary>
    public DateTime BirthDate { get; set; }

    /// <summary>
    /// 指纹文件路径
    /// </summary>
    public string? FingerprintPath { get; set; }

    /// <summary>
    /// 签发机关
    /// </summary>
    public string? IssuingAuthority { get; set; }
}