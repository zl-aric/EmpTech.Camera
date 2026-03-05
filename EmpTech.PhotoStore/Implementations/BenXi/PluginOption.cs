using EmpTech.Core.Option;

namespace EmpTech.PhotoStore.Implementations.BenXi;

/// <summary>
/// 本溪照相设备照片平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 地址信息
    /// </summary>
    public string Url { get; set; }
}