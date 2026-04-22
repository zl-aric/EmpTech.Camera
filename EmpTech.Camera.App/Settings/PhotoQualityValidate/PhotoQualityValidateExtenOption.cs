using System.Collections.Generic;
using EmpTech.Core.Enums;
using EmpTech.Core.Option;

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

    public PhotoQualityValidateExtenOption()
    {
        Runtime = PeripheralDeviceRuntime.Mock;
    }
}
