using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;
using Newtonsoft.Json;

namespace EmpTech.QualityValidate.Plugins.HuBei;

/// <summary>
/// 湖北天创照片检测配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoQualityValidate/HuBei.json";
    /// <summary>
    /// 服务地址前缀（如 http://ip:port）
    /// </summary>
    [OptionDisplay("服务地址前缀")]
    public string Ip { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    [OptionDisplay("用户名")]
    public string User { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    [OptionDisplay("密码")]
    public string Password { get; set; }

    /// <summary>
    /// 是否下载质检后照片（0=否，1=是）
    /// </summary>
    [OptionDisplay("是否下载质检后照片(0/1)")]
    public string DownloadPSPhoto { get; set; }

    /// <summary>
    /// 下载照片保存路径
    /// </summary>
    [OptionDisplay("下载照片保存路径")]
    public string DownloadSavePath { get; set; }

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
