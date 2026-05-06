using System.Collections.Generic;
using BusinessTypeEnum = EmpTech.Camera.Data.Enums.BusinessType;

namespace EmpTech.Camera.App.Settings.PhotoStore;

/// <summary>
/// 业务类型的照片存储配置（支持多选多个存储插件）
/// </summary>
public class BusinessTypePhotoStoreConfig
{
    /// <summary>
    /// 业务类型
    /// </summary>
    public BusinessTypeEnum BusinessType { get; set; }

    /// <summary>
    /// 是否开启照片存储
    /// </summary>
    public bool PhotoStoreEnabled { get; set; }

    /// <summary>
    /// 选中的照片存储插件 Key 列表
    /// </summary>
    public List<string> SelectedPluginKeys { get; set; } = [];
}
