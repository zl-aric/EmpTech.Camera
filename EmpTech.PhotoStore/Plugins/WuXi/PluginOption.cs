using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.WuXi;

/// <summary>
/// 无锡大屏照片上传接口配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/WuXi.json";

    /// <summary>
    /// 接口地址
    /// </summary>
    [OptionDisplay("接口地址")]
    public string Url { get; set; }

    /// <summary>
    /// 用户名（HTTP Basic Auth）
    /// </summary>
    [OptionDisplay("用户名")]
    public string User { get; set; }

    /// <summary>
    /// 密码（HTTP Basic Auth）
    /// </summary>
    [OptionDisplay("密码")]
    public string Password { get; set; }

    /// <summary>
    /// 是否叫号（0=否，1=是）
    /// </summary>
    [OptionDisplay("是否叫号(0/1)")]
    public string IsJH { get; set; }

    /// <summary>
    /// 叫号地址
    /// </summary>
    [OptionDisplay("叫号地址")]
    public string JHDZ { get; set; }
}
