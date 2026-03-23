using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

namespace EmpTech.PhotoStore.Implementations.QingDao;

/// <summary>
/// 青岛统一照片库（新版）配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 主接口地址
    /// </summary>
    [OptionDisplay("主接口地址")]
    public string Url { get; set; }

    /// <summary>
    /// Session认证地址（sesUrl）
    /// </summary>
    [OptionDisplay("Session认证地址")]
    public string SesUrl { get; set; }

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
}
