using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;
using Newtonsoft.Json;

namespace EmpTech.QualityValidate.Plugins.HNHZ;

/// <summary>
/// 海南户政照片检测平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoQualityValidate/HNHZ.json";

    /// <summary>
    /// 用户名
    /// </summary>
    [OptionDisplay("用户名")]
    public string UserName { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    [OptionDisplay("密码")]
    public string Password { get; set; }

    /// <summary>
    /// 质检接口地址
    /// </summary>
    [OptionDisplay("质检接口地址")]
    public string CheckUrl { get; set; }
}
