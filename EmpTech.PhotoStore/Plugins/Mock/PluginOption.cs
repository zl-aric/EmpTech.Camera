using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.Mock;

/// <summary>
/// 模拟上传插件配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/Mock.json";

    /// <summary>
    /// ErrorRate
    /// 模拟错误率（0~100），表示上传失败的概率百分比
    /// </summary>
    [OptionDisplay("模拟错误率(%)")]
    public int ErrorRate { get; set; } = 30;

    /// <summary>
    /// DelayMs
    /// 模拟延迟时间（毫秒）
    /// </summary>
    [OptionDisplay("模拟延迟(ms)")]
    public int DelayMs { get; set; } = 2000;
}
