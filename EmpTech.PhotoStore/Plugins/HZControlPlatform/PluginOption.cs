using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.HZControlPlatform;

/// <summary>
/// 户政管控平台上传接口配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/HZControlPlatform.json";

    /// <summary>
    /// 服务地址
    /// </summary>
    [OptionDisplay("服务地址")]
    public string Url { get; set; }

    /// <summary>
    /// 转调地址
    /// </summary>
    [OptionDisplay("转调地址")]
    public string TransfersUrl { get; set; }

    /// <summary>
    /// 用户名（设备编号）
    /// </summary>
    [OptionDisplay("用户名(设备编号)")]
    public string User { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    [OptionDisplay("密码")]
    public string Password { get; set; }

    /// <summary>
    /// 租户ID
    /// </summary>
    [OptionDisplay("租户ID")]
    public string TenantId { get; set; }
}
