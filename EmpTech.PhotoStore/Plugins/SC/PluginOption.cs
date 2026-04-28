using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.SC;

/// <summary>
/// 四川户政上传接口配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/SC.json";

    /// <summary>
    /// 质检接口地址
    /// </summary>
    [OptionDisplay("质检接口地址")]
    public string CheckUrl { get; set; }

    /// <summary>
    /// 人证比对接口地址
    /// </summary>
    [OptionDisplay("人证比对接口地址")]
    public string CompUrl { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    [OptionDisplay("用户ID")]
    public string UserId { get; set; }

    /// <summary>
    /// 客户ID
    /// </summary>
    [OptionDisplay("客户ID")]
    public string CustomeId { get; set; }

    /// <summary>
    /// 归档ID
    /// </summary>
    [OptionDisplay("归档ID")]
    public string Ggid { get; set; }

    /// <summary>
    /// 退件次数
    /// </summary>
    [OptionDisplay("退件次数")]
    public string TjCount { get; set; }

    /// <summary>
    /// 退件原因
    /// </summary>
    [OptionDisplay("退件原因")]
    public string Tjyy { get; set; }

    /// <summary>
    /// 上传次数
    /// </summary>
    [OptionDisplay("上传次数")]
    public string UpCount { get; set; }

    /// <summary>
    /// 重试次数
    /// </summary>
    [OptionDisplay("重试次数")]
    public int RetryTime { get; set; }

    /// <summary>
    /// 人证比对最低分数
    /// </summary>
    [OptionDisplay("比对最低分数")]
    public double Score { get; set; }

    /// <summary>
    /// 是否启用人证比对
    /// </summary>
    [OptionDisplay("启用人证比对")]
    public bool UseComp { get; set; }

    /// <summary>
    /// 是否启用质检
    /// </summary>
    [OptionDisplay("启用质检")]
    public bool UseCheck { get; set; }

    /// <summary>
    /// 是否上传到统一照片库
    /// </summary>
    [OptionDisplay("上传统一照片库")]
    public bool UpPhotoLib { get; set; }

    /// <summary>
    /// 是否压缩原图
    /// </summary>
    [OptionDisplay("压缩原图")]
    public bool CompressOrg { get; set; } = true;
}
