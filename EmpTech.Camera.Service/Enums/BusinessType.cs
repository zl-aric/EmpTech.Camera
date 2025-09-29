using System.ComponentModel;

namespace EmpTech.Camera.Service.Enums;

/// <summary>
/// 业务类型
/// </summary>
public enum BusinessType
{
    /// <summary>
    /// 未知类型
    /// </summary>
    [Description("未知")] None,

    /// <summary>
    /// 出入境业务
    /// </summary>
    [Description("出入境")] ExitAndEntry,

    /// <summary>
    /// 身份证业务
    /// </summary>
    [Description("身份证")] IDCard,

    /// <summary>
    /// 社保卡业务
    /// </summary>
    [Description("社保卡")] SocialInsuranceCard,

    /// <summary>
    /// 驾驶证业务
    /// </summary>
    [Description("驾驶证")] DrivingLicence
}