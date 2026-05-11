using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.SDYTMP;

/// <summary>
/// 山东一体化母片上传配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/SDYTMP.json";

    /// <summary>
    /// 上传接口地址
    /// </summary>
    [OptionDisplay("上传接口地址")]
    public string Url { get; set; }

    /// <summary>
    /// 所属单位代码
    /// </summary>
    [OptionDisplay("所属单位代码")]
    public string SSDM { get; set; }

    /// <summary>
    /// 业务办理单位名称
    /// </summary>
    [OptionDisplay("业务办理单位名称")]
    public string YWBLDMC { get; set; }

    /// <summary>
    /// 采集终端编码
    /// </summary>
    [OptionDisplay("采集终端编码")]
    public string CJZDBM { get; set; }
}
