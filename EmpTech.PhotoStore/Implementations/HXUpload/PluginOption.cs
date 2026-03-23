using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

namespace EmpTech.PhotoStore.Implementations.HXUpload;

/// <summary>
/// 航信大集中系统配置项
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

    /// <summary>
    /// 系统名称
    /// </summary>
    [OptionDisplay("系统名称")]
    public string SystemName { get; set; }

    /// <summary>
    /// 采集站点编码
    /// </summary>
    [OptionDisplay("采集站点编码")]
    public string Cjzdbm { get; set; }

    /// <summary>
    /// 是否使用身份证号作为上传编号（出入境/蓝皮类型）
    /// </summary>
    [OptionDisplay("使用身份证号")]
    public bool UseIdCardNo { get; set; }

    /// <summary>
    /// 是否使用护照号作为上传编号（外国人/再入境类型）
    /// </summary>
    [OptionDisplay("使用护照号")]
    public bool UsePassport { get; set; }
}
