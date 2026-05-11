using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;
using Newtonsoft.Json;

namespace EmpTech.QualityValidate.Plugins.HuNan;

/// <summary>
/// 湖南新质检平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoQualityValidate/HuNan.json";
    /// <summary>
    /// 照片上传接口地址
    /// </summary>
    [OptionDisplay("照片上传接口地址")]
    public string UploadUrl { get; set; }

    /// <summary>
    /// 照片查询接口地址
    /// </summary>
    [OptionDisplay("照片查询接口地址")]
    public string QueryUrl { get; set; }

    /// <summary>
    /// 设备IP地址（用于生成照片编号）
    /// </summary>
    [OptionDisplay("设备IP地址")]
    public string Ip { get; set; }

    /// <summary>
    /// 部门ID
    /// </summary>
    [OptionDisplay("部门ID")]
    public string DeptId { get; set; }

    /// <summary>
    /// 授权文件ID
    /// </summary>
    [OptionDisplay("授权文件ID")]
    public string LicenseId { get; set; }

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
