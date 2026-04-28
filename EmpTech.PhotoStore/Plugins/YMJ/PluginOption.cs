using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.YMJ;

/// <summary>
/// 移民局统一接口平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/YMJ.json";

    /// <summary>
    /// WebService 地址
    /// </summary>
    [OptionDisplay("WebService地址")]
    public string Url { get; set; }

    /// <summary>
    /// 登录账号
    /// </summary>
    [OptionDisplay("登录账号")]
    public string UserName { get; set; }

    /// <summary>
    /// 登录密码
    /// </summary>
    [OptionDisplay("登录密码")]
    public string Password { get; set; }

    /// <summary>
    /// 系统名称
    /// </summary>
    [OptionDisplay("系统名称")]
    public string SystemName { get; set; } = "Emperor";

    /// <summary>
    /// 采集站点编码
    /// </summary>
    [OptionDisplay("采集站点编码")]
    public string Cjzdbm { get; set; }
    
    /// <summary>
    /// 是否通过联网平台获取业务编号
    /// </summary>
    [OptionDisplay("使用联网平台编号")]
    public bool UseHT { get; set; }

    /// <summary>
    /// 测试模式（直接返回成功）
    /// </summary>
    [OptionDisplay("测试模式")]
    public bool IsTest { get; set; }
}
