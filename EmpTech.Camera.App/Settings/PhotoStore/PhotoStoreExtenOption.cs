using System.Collections.Generic;
using EmpTech.Camera.Data.Enums;
using EmpTech.Core.Enums;
using EmpTech.Core.Option;
using BusinessTypeEnum = EmpTech.Camera.Data.Enums.BusinessType;

namespace EmpTech.Camera.App.Settings.PhotoStore;

/// <summary>
/// 照片存储扩展配置
/// </summary>
public class PhotoStoreExtenOption : BaseOption<PhotoStoreExtenOption>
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
    /// 各业务类型的照片存储配置
    /// </summary>
    public List<BusinessTypePhotoStoreConfig> PhotoStoreConfigs { get; set; } = [];

    public PhotoStoreExtenOption()
    {
        Runtime = PeripheralDeviceRuntime.Mock;

        // 各业务类型的默认照片存储配置
        this.PhotoStoreConfigs =
        [
            new BusinessTypePhotoStoreConfig { BusinessType = BusinessTypeEnum.ExitAndEntry, PhotoStoreEnabled = false, SelectedPluginKeys = [] },
            new BusinessTypePhotoStoreConfig { BusinessType = BusinessTypeEnum.IDCard, PhotoStoreEnabled = false, SelectedPluginKeys = [] },
            new BusinessTypePhotoStoreConfig { BusinessType = BusinessTypeEnum.SocialSecurity, PhotoStoreEnabled = false, SelectedPluginKeys = [] },
            new BusinessTypePhotoStoreConfig { BusinessType = BusinessTypeEnum.DriverLicense, PhotoStoreEnabled = false, SelectedPluginKeys = [] }
        ];
    }
}
