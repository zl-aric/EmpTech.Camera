using System.Collections.Generic;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Settings.PhotoQualityValidate;
using EmpTech.Camera.Data.Enums;
using EmpTech.Core.Option;
using BusinessTypeEnum = EmpTech.Camera.Data.Enums.BusinessType;

namespace EmpTech.Camera.App.Settings.BType;

/// <summary>
/// 业务类型配置项（独立于 GeneralOption）
/// </summary>
public class BTypeOption : BaseOption<BTypeOption>
{
    /// <summary>
    /// 启用的业务类型（Flags 枚举）
    /// </summary>
    public BusinessTypeEnum BusinessType { get; set; }

    /// <summary>
    /// 业务编码生成规则
    /// </summary>
    public BusinessNoType BusinessNoType { get; set; }

    /// <summary>
    /// 前缀（业务编码生成规则为"通过航信接口生成"时使用）
    /// </summary>
    public string Prefix { get; set; }

    /// <summary>
    /// 行政区划代码（业务编码生成规则为"通过航信接口生成"时使用）
    /// </summary>
    public string AreaCode { get; set; }

    /// <summary>
    /// 各业务类型的照片质量检测配置
    /// </summary>
    public List<BusinessTypeQualityValidateConfig> BusinessTypeConfigs { get; set; } = [];

    public BTypeOption()
    {
        this.BusinessType = BusinessTypeEnum.ExitAndEntry | BusinessTypeEnum.IDCard | BusinessTypeEnum.DriverLicense;
        this.BusinessNoType = BusinessNoType.Custom;
        this.AreaCode = "123456";
        this.Prefix = "test";
    }
}
