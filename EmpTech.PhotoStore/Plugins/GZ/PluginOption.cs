using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.GZ;

/// <summary>
/// 广州雄帝天健数据库上传插件配置项
/// 可配置雄帝(XD)和天健(TJ)两路接口，分别独立开关
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/GZ.json";

    // ---- 雄帝 eecmisws ----

    /// <summary>
    /// 是否启用雄帝上传
    /// </summary>
    [OptionDisplay("启用雄帝上传")]
    public bool UseXD { get; set; }

    /// <summary>
    /// 雄帝服务地址
    /// </summary>
    [OptionDisplay("雄帝服务地址")]
    public string XDUrl { get; set; }

    /// <summary>
    /// 雄帝用户名
    /// </summary>
    [OptionDisplay("雄帝用户名")]
    public string XDUserName { get; set; }

    /// <summary>
    /// 雄帝密码
    /// </summary>
    [OptionDisplay("雄帝密码")]
    public string XDPassword { get; set; }

    // ---- 天健 CommonService ----

    /// <summary>
    /// 是否启用天健上传
    /// </summary>
    [OptionDisplay("启用天健上传")]
    public bool UseTJ { get; set; }

    /// <summary>
    /// 天健服务地址
    /// </summary>
    [OptionDisplay("天健服务地址")]
    public string TJUrl { get; set; }

    /// <summary>
    /// 天健用户名
    /// </summary>
    [OptionDisplay("天健用户名")]
    public string TJUserName { get; set; }

    /// <summary>
    /// 天健密码
    /// </summary>
    [OptionDisplay("天健密码")]
    public string TJPassword { get; set; }

    // ---- 公共 ----

    /// <summary>
    /// 行政区划编号
    /// </summary>
    [OptionDisplay("行政区划编号")]
    public string CityCode { get; set; }

    /// <summary>
    /// 设备编号
    /// </summary>
    [OptionDisplay("设备编号")]
    public string DeviceId { get; set; }

    /// <summary>
    /// 身份证命名开关（出入境用身份证号，外国人用护照号）
    /// </summary>
    [OptionDisplay("身份证命名")]
    public bool IsIdCardSerial { get; set; }
}
