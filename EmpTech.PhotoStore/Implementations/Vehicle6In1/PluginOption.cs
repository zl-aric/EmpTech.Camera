using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

namespace EmpTech.PhotoStore.Implementations.Vehicle6In1;

/// <summary>
/// 车管六合一照片上传接口配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 接口地址
    /// </summary>
    [OptionDisplay("接口地址")]
    public string Url { get; set; }

    /// <summary>
    /// 设备编号
    /// </summary>
    [OptionDisplay("设备编号")]
    public string DeviceNo { get; set; }
}
