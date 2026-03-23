using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

namespace EmpTech.PhotoStore.Implementations.TJUpload;

/// <summary>
/// 天健上传接口配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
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
}
