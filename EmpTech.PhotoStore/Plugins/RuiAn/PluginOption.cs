using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.RuiAn;

/// <summary>
/// 瑞安照片上传插件配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/RuiAn.json";

    /// <summary>
    /// 接口地址
    /// </summary>
    [OptionDisplay("接口地址")]
    public string Url { get; set; }

    /// <summary>
    /// 设备编号
    /// </summary>
    [OptionDisplay("设备编号")]
    public string DeviceNo { get; set; }

    /// <summary>
    /// 设备类型
    /// </summary>
    [OptionDisplay("设备类型")]
    public string DeviceType { get; set; }

    /// <summary>
    /// 单位编号
    /// </summary>
    [OptionDisplay("单位编号")]
    public string Dwbh { get; set; }
}
