using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;
using Newtonsoft.Json;

namespace EmpTech.QualityValidate.Plugins.HuNanTemp;

/// <summary>
/// 湖南Temp质检平台配置项（上传即同步返回质检结果）
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoQualityValidate/HuNanTemp.json";
    /// <summary>
    /// 照片上传接口地址
    /// </summary>
    [OptionDisplay("照片上传接口地址")]
    public string UploadUrl { get; set; }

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
}
