using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

namespace EmpTech.PhotoStore.Implementations.ChongQing;

/// <summary>
/// 重庆质检平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 地址信息
    /// </summary>
    [OptionDisplay("地址信息")]
    public string Url { get; set; }

    /// <summary>
    /// 查询接口地址
    /// </summary>
    [OptionDisplay("查询接口地址")]
    public string QueryUrl { get; set; }

    /// <summary>
    /// 自助设备接入全国系统的账号
    /// </summary>
    [OptionDisplay("自助设备接入全国系统的账号")]
    public string LoginUserName { get; set; }

    /// <summary>
    /// 自助设备接口全国系统账号的密码
    /// </summary>
    [OptionDisplay("自助设备接口全国系统账号的密码")]
    public string LoginPassWord { get; set; }
}