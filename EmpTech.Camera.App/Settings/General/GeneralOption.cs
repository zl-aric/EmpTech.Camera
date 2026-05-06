using EmpTech.Camera.App.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Core;
using EmpTech.Core.Enums;
using EmpTech.Core.Extension;
using EmpTech.Core.Option;
using BusinessTypeEnum = EmpTech.Camera.Data.Enums.BusinessType;

namespace EmpTech.Camera.App.Settings.General;

public class GeneralOption : BaseOption<GeneralOption>
{
    public CaptureMode CaptureMode { get; set; }

    public PeripheralDeviceRuntime IOControlRuntime { get; set; }

    public IdentityDeviceType DeviceType { get; set; }

    public string DeviceNo { get; set; }

    public string Organization { get; set; }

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
    /// 启用的业务类型（Flags 枚举）
    /// </summary>
    public BusinessTypeEnum BusinessType { get; set; }

    /// <summary>
    /// 默认的主业务类型
    /// </summary>
    public BusinessTypeEnum DefaultBusinessType { get; set; }

    public GeneralOption()
    {
        this.CaptureMode = CaptureMode.Single;
        this.DeviceType = IdentityDeviceType.IdCardReader;
        this.DeviceNo = "EMP2931A-0001";
        this.Organization = "东新分局出入境";
        this.IOControlRuntime = PeripheralDeviceRuntime.Mock;
        this.BusinessNoType = BusinessNoType.Custom;
        this.AreaCode = "123456";
        this.Prefix = "test";
        this.BusinessType = BusinessTypeEnum.ExitAndEntry | BusinessTypeEnum.IDCard | BusinessTypeEnum.DriverLicense;
        this.DefaultBusinessType = BusinessTypeEnum.ExitAndEntry;
    }
}
