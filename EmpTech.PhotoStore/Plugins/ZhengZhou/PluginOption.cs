using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.ZhengZhou;

/// <summary>
/// 郑州出入境照片上传插件配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/ZhengZhou.json";

    /// <summary>
    /// Token 获取地址
    /// </summary>
    [OptionDisplay("Token获取地址")]
    public string TokenUrl { get; set; }

    /// <summary>
    /// 照片上传地址
    /// </summary>
    [OptionDisplay("照片上传地址")]
    public string UploadUrl { get; set; }

    /// <summary>
    /// 换证信息上传地址
    /// </summary>
    [OptionDisplay("换证信息上传地址")]
    public string UploadHCUrl { get; set; }

    /// <summary>
    /// 设备编号
    /// </summary>
    [OptionDisplay("设备编号")]
    public string DeviceNo { get; set; }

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
    /// OAuth2 client_id
    /// </summary>
    [OptionDisplay("client_id")]
    public string ClientId { get; set; }

    /// <summary>
    /// OAuth2 client_secret
    /// </summary>
    [OptionDisplay("client_secret")]
    public string ClientSecret { get; set; }
}
