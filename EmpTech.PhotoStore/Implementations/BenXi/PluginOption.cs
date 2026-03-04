using EmpTech.Core.Option;

namespace EmpTech.PhotoStore.Implementations.BenXi;

public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 地址信息
    /// </summary>
    public string Url { get; set; }
}