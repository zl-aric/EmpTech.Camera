using EmpTech.Core.Enums;

namespace EmpTech.DisIDCardReader;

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

    /// <summary>
    /// 部门
    /// </summary>
    public required string Department { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public required string Address { get; set; }

    /// <summary>
    /// 颁发日期
    /// </summary>
    public DateTime IssueDate { get; set; }

    /// <summary>
    /// 有效期
    /// </summary>
    public DateTime ExpiryDate { get; set; }


    /// <summary>
    /// 出生日期
    /// </summary>
    public DateTime BirthDate { get; set; }
}