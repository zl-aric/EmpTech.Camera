using EmpTech.Core.Option;

namespace EmpTech.PhotoStore.Implementations.ChongQing;

/// <summary>
/// 重庆质检平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 地址信息
    /// </summary>
    public string Url { get; set; }
    
    /// <summary>
    /// 查询接口地址
    /// </summary>
    public string QueryUrl { get; set; }

    /// <summary>
    /// 自助设备接入全国系统的账号
    /// </summary>
    public string LoginUserName { get; set; }
    
    /// <summary>
    /// 自助设备接口全国系统账号的密码
    /// </summary>
    public string LoginPassWord { get; set; }
}