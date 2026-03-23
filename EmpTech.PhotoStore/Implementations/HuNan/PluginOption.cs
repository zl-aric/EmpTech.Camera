using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

namespace EmpTech.PhotoStore.Implementations.HuNan;

/// <summary>
/// 湖南新质检平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 照片上传接口地址
    /// </summary>
    [OptionDisplay("照片上传接口地址")]
    public string UploadUrl { get; set; }

    /// <summary>
    /// 照片查询接口地址
    /// </summary>
    [OptionDisplay("照片查询接口地址")]
    public string QueryUrl { get; set; }

    /// <summary>
    /// 设备IP地址（用于生成照片编号）
    /// </summary>
    [OptionDisplay("设备IP地址")]
    public string Ip { get; set; }

    /// <summary>
    /// 部门ID
    /// </summary>
    [OptionDisplay("部门ID")]
    public string DeptId { get; set; }

    /// <summary>
    /// 授权文件ID
    /// </summary>
    [OptionDisplay("授权文件ID")]
    public string LicenseId { get; set; }
}
