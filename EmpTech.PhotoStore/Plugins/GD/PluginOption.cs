using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.GD;

/// <summary>
/// 广东雄帝照片上传插件配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/GD.json";

    /// <summary>
    /// SOAP 服务地址
    /// </summary>
    [OptionDisplay("服务地址")]
    public string Url { get; set; }

    /// <summary>
    /// 登录用户名
    /// </summary>
    [OptionDisplay("用户名")]
    public string UserName { get; set; }

    /// <summary>
    /// 登录密码
    /// </summary>
    [OptionDisplay("密码")]
    public string Password { get; set; }

    /// <summary>
    /// 行政区划编号（至少6位）
    /// </summary>
    [OptionDisplay("行政区划编号")]
    public string CityCode { get; set; }

    /// <summary>
    /// 设备编号（至少4位）
    /// </summary>
    [OptionDisplay("设备编号")]
    public string DeviceNo { get; set; }
}
