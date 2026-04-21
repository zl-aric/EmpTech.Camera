using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;
using Newtonsoft.Json;

namespace EmpTech.QualityValidate.Plugins.ChongQing;

/// <summary>
/// 重庆质检平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoQualityValidate/ChongQing.json";
    /// <summary>
    /// 地址信息
    /// </summary>
    [OptionDisplay("地址信息")]
    public string Url { get; set; }

    /// <summary>
    /// 查询接口地址
    /// </summary>
    [OptionDisplay("查询接口地址")]
    public string QueryUrl { get; set; }

    /// <summary>
    /// 自助设备接入全国系统的账号
    /// </summary>
    [OptionDisplay("自助设备接入全国系统的账号")]
    public string LoginUserName { get; set; }

    /// <summary>
    /// 自助设备接口全国系统账号的密码
    /// </summary>
    [OptionDisplay("自助设备接口全国系统账号的密码")]
    public string LoginPassWord { get; set; }

    /// <summary>
    /// 查询接口最大重试次数
    /// </summary>
    [OptionDisplay("查询接口最大重试次数")]
    public int QueryMaxTimes { get; set; } = 300;

    /// <summary>
    /// 查询接口重试间隔(毫秒)
    /// </summary>
    [OptionDisplay("查询接口重试间隔")]
    public int Interval { get; set; } = 1000;
}