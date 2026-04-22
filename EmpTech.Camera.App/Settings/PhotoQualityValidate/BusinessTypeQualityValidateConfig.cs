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
    /// 是否开启照片质量检测
    /// </summary>
    public bool QualityValidateEnabled { get; set; }

    /// <summary>
    /// 选中的照片质量检测插件 Key
    /// </summary>
    public string? SelectedPluginKey { get; set; }
}
