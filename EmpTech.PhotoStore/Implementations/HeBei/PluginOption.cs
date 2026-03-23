using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

namespace EmpTech.PhotoStore.Implementations.HeBei;

/// <summary>
/// 河北出入境照片上传插件配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 接口地址（初始化/上传）
    /// </summary>
    [OptionDisplay("接口地址")]
    public string Url { get; set; }

    /// <summary>
    /// 接口密钥 KEY
    /// </summary>
    [OptionDisplay("接口密钥")]
    public string Key { get; set; }
}
