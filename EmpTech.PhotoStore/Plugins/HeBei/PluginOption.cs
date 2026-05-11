using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.HeBei;

/// <summary>
/// 河北出入境照片上传插件配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/HeBei.json";

    /// <summary>
    /// 接口地址（初始化/上传）
    /// </summary>
    [OptionDisplay("接口地址")]
    public string Url { get; set; }

    /// <summary>
    /// 接口密钥 KEY
    /// </summary>
    [OptionDisplay("接口密钥")]
    public string Key { get; set; }
}
