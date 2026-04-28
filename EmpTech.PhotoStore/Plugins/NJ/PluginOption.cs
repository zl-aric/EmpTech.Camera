using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.NJ;

/// <summary>
/// 南京统一照片上传平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/NJ.json";

    /// <summary>
    /// WebService 地址（ASMX 服务地址）
    /// </summary>
    [OptionDisplay("WebService地址")]
    public string Url { get; set; }

    /// <summary>
    /// 设备IP
    /// </summary>
    [OptionDisplay("设备IP")]
    public string IP { get; set; }

    /// <summary>
    /// 设备MAC地址
    /// </summary>
    [OptionDisplay("设备MAC地址")]
    public string MAC { get; set; }

    /// <summary>
    /// 设备编号
    /// </summary>
    [OptionDisplay("设备编号")]
    public string DeviceNo { get; set; }
}
