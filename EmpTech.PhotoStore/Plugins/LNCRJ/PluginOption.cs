using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.LNCRJ;

/// <summary>
/// 辽宁出入境照片上传接口配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/LNCRJ.json";

    /// <summary>
    /// WebService 地址
    /// </summary>
    [OptionDisplay("WebService地址")]
    public string Url { get; set; }

    /// <summary>
    /// 市行政编码（必须4位）
    /// </summary>
    [OptionDisplay("市行政编码(4位)")]
    public string CityCode { get; set; }

    /// <summary>
    /// 设备编码（必须2位）
    /// </summary>
    [OptionDisplay("设备编码(2位)")]
    public string DeviceCode { get; set; }
}
