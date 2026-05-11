using System.Collections.Generic;
using BusinessTypeEnum = EmpTech.Camera.Data.Enums.BusinessType;

namespace EmpTech.Camera.App.Settings.PhotoQualityValidate;

/// <summary>
/// 业务类型的照片质量检测配置
/// </summary>
public class BusinessTypeQualityValidateConfig
{
    /// <summary>
    /// 业务类型
    /// </summary>
    public BusinessTypeEnum BusinessType { get; set; }

    /// <summary>
    /// 选中的照片质量检测插件 Key 列表（列表非空即表示该业务类型启用了质检）
    /// </summary>
    public List<string> SelectedPluginKeys { get; set; } = [];
}
