using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

namespace EmpTech.PhotoStore.Implementations.QingDaoOld;

/// <summary>
/// 青岛统一照片库（旧版）配置项，无 SesUrl
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 主接口地址
    /// </summary>
    [OptionDisplay("主接口地址")]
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
}
