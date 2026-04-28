using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.WuXiDrive;

/// <summary>
/// 无锡驾驶证上传插件配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/WuXiDrive.json";

    /// <summary>
    /// WebService 地址
    /// </summary>
    [OptionDisplay("WebService地址")]
    public string Url { get; set; }

    /// <summary>
    /// 登录名
    /// </summary>
    [OptionDisplay("登录名")]
    public string LoginName { get; set; }

    /// <summary>
    /// AppKey
    /// </summary>
    [OptionDisplay("AppKey")]
    public string AppKey { get; set; }

    /// <summary>
    /// 设备序列号(SN)
    /// </summary>
    [OptionDisplay("设备序列号")]
    public string SN { get; set; }

    /// <summary>
    /// 计算机名
    /// </summary>
    [OptionDisplay("计算机名")]
    public string PCName { get; set; }

    /// <summary>
    /// 计算机IP
    /// </summary>
    [OptionDisplay("计算机IP")]
    public string PCIP { get; set; }

    /// <summary>
    /// 计算机MAC地址
    /// </summary>
    [OptionDisplay("计算机MAC")]
    public string PCMAC { get; set; }
}
