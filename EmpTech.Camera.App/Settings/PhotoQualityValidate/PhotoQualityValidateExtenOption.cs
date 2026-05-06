using System.Collections.Generic;
using EmpTech.Camera.Data.Enums;
using EmpTech.Core.Enums;
using EmpTech.Core.Option;
using BusinessTypeEnum = EmpTech.Camera.Data.Enums.BusinessType;

namespace EmpTech.Camera.App.Settings.PhotoQualityValidate;

/// <summary>
/// 照片质量检测扩展配置
/// </summary>
public class PhotoQualityValidateExtenOption : BaseOption<PhotoQualityValidateExtenOption>
{
    /// <summary>
    /// 是否启用
    /// </summary>
    public bool Enable { get; set; }
    
    /// <summary>
    /// 运行时模式
    /// </summary>
    public PeripheralDeviceRuntime Runtime { get; set; }

    /// <summary>
    /// 真实模式下选中的插件 Key 列表
    /// </summary>
    public List<string> SelectedPluginKeys { get; set; } = [];

    /// <summary>
    /// 各业务类型的照片质量检测配置
    /// </summary>
    public List<BusinessTypeQualityValidateConfig> BusinessTypeConfigs { get; set; } = [];

    public PhotoQualityValidateExtenOption()
    {
        Runtime = PeripheralDeviceRuntime.Mock;

        // 各业务类型的默认质检配置
        this.BusinessTypeConfigs =
        [
            new BusinessTypeQualityValidateConfig { BusinessType = BusinessTypeEnum.ExitAndEntry, QualityValidateEnabled = false, SelectedPluginKey = null },
            new BusinessTypeQualityValidateConfig { BusinessType = BusinessTypeEnum.IDCard, QualityValidateEnabled = false, SelectedPluginKey = null },
            new BusinessTypeQualityValidateConfig { BusinessType = BusinessTypeEnum.SocialSecurity, QualityValidateEnabled = false, SelectedPluginKey = null },
            new BusinessTypeQualityValidateConfig { BusinessType = BusinessTypeEnum.DriverLicense, QualityValidateEnabled = false, SelectedPluginKey = null }
        ];
    }
}
