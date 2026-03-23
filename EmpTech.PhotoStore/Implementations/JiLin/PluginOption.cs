using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

namespace EmpTech.PhotoStore.Implementations.JiLin;

/// <summary>
/// 吉林出入境照片上传接口配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// WebService 地址
    /// </summary>
    [OptionDisplay("WebService地址")]
    public string Url { get; set; }

    /// <summary>
    /// 是否使用身份证号作为上传编号（出入境类型）
    /// </summary>
    [OptionDisplay("使用身份证号")]
    public bool UseIdCardNo { get; set; }
}
