using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

namespace EmpTech.PhotoStore.Implementations.BenXi;

/// <summary>
/// 本溪照相设备照片平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 地址信息
    /// </summary>
    [OptionDisplay("地址信息")]
    public string Url { get; set; }
}