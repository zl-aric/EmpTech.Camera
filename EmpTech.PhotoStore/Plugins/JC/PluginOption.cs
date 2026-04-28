using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.JC;

/// <summary>
/// 金诚上传插件配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/JC.json";

    /// <summary>
    /// 接口地址
    /// </summary>
    [OptionDisplay("接口地址")]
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
}
