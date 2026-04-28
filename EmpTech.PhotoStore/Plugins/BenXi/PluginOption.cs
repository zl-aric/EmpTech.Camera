using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.BenXi;

/// <summary>
/// 本溪照相设备照片平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/BenXi.json";

    /// <summary>
    /// 地址信息
    /// </summary>
    [OptionDisplay("地址信息")]
    public string Url { get; set; }
}