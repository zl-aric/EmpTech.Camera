using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;
using Newtonsoft.Json;

namespace EmpTech.QualityValidate.Plugins.ChengDu;

/// <summary>
/// 成都人工审核平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoQualityValidate/ChengDu.json";
    /// <summary>
    /// 最大查询次数
    /// </summary>
    [OptionDisplay("最大查询次数")]
    public int MaxQueryAttempts { get; set; }

    /// <summary>
    /// 查询间隔时间秒
    /// </summary>
    [OptionDisplay("查询间隔时间(秒)")]
    public int QueryIntervalSeconds { get; set; }

    /// <summary>
    /// 人检接口地址
    /// </summary>
    [OptionDisplay("人检接口地址")]
    public string Url { get; set; }

    /// <summary>
    /// 人检平台的用户ID
    /// </summary>
    [OptionDisplay("用户ID")]
    public string UserId { get; set; }

    /// <summary>
    /// 人检平台的密码
    /// </summary>
    [OptionDisplay("密码")]
    public string Password { get; set; }

    /// <summary>
    /// 人检平台的设备ID
    /// </summary>
    [OptionDisplay("设备ID")]
    public string DeviceId { get; set; }

    /// <summary>
    /// 人检图片存储路径
    /// </summary>
    [OptionDisplay("人检图片存储路径")]
    public string StoragePath { get; set; }

    public PluginOption()
    {
        Url = "http://10.65.16.151:8089/bussiness/photo/aspx/PhotoClientService.aspx";
        UserId = "default_user";
        Password = "default_password";
        DeviceId = "default_device";
        MaxQueryAttempts = 10;
        QueryIntervalSeconds = 2;
        StoragePath = Path.Combine(AppContext.BaseDirectory, "ManualCheckStorage");
    }
}
