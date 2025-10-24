using System.ComponentModel;

namespace EmpTech.Camera.Service.Enums;

/// <summary>
/// 业务类型
/// </summary>
[Flags]
public enum BusinessType
{
    [Description("出入境")] ExitAndEntry = 1 << 0,
    [Description("身份证")] IDCard = 1 << 1,
    [Description("社保卡")] SocialInsuranceCard = 1 << 2,
    [Description("驾驶证")] DrivingLicence = 1 << 3
}