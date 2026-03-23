using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

namespace EmpTech.PhotoStore.Implementations.HuBei;

/// <summary>
/// 湖北天创照片检测配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 服务地址前缀（如 http://ip:port）
    /// </summary>
    [OptionDisplay("服务地址前缀")]
    public string Ip { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    [OptionDisplay("用户名")]
    public string User { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    [OptionDisplay("密码")]
    public string Password { get; set; }

    /// <summary>
    /// 是否下载质检后照片（0=否，1=是）
    /// </summary>
    [OptionDisplay("是否下载质检后照片(0/1)")]
    public string DownloadPSPhoto { get; set; }

    /// <summary>
    /// 下载照片保存路径
    /// </summary>
    [OptionDisplay("下载照片保存路径")]
    public string DownloadSavePath { get; set; }
}
