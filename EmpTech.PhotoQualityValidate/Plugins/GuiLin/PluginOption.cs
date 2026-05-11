using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;
using Newtonsoft.Json;

namespace EmpTech.QualityValidate.Plugins.GuiLin;

/// <summary>
/// 桂林质检平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoQualityValidate/GuiLin.json";
    /// <summary>
    /// 地址信息
    /// </summary>
    [OptionDisplay("地址信息")]
    public string Url { get; set; }

    /// <summary>
    /// 查询接口地址
    /// </summary>
    [OptionDisplay("查询接口地址")]
    public string QueryUrl { get; set; }

    /// <summary>
    /// 系统分配的用户ID
    /// </summary>
    [OptionDisplay("系统分配的用户ID")]
    public string UID { get; set; }

    /// <summary>
    /// 系统分配的终端ID
    /// </summary>
    [OptionDisplay("系统分配的终端ID")]
    public string DID { get; set; }

    /// <summary>
    /// 操作秘钥
    /// </summary>
    [OptionDisplay("操作秘钥")]
    public string PWD { get; set; }

    /// <summary>
    /// 是否可以下载图片
    /// </summary>
    [OptionDisplay("是否可以下载图片")]
    public bool EnableDownloadPhoto { get; set; }

    /// <summary>
    /// 图片下载存储位置
    /// </summary>
    [OptionDisplay("图片下载存储位置")]
    public string DownloadPhotoPath { get; set; }
    
    /// <summary>
    /// 是否保存质检失败的图片
    /// </summary>
    [OptionDisplay("是否保存质检失败的图片")]
    public bool EnableSaveFailedPhoto { get; set; }

    /// <summary>
    /// 错误图片存储目录
    /// </summary>
    [OptionDisplay("质检失败的图片存储位置")]
    public string FailedStoreFolder { get; set; }
    
    /// <summary>
    /// 查询接口最大重试次数
    /// </summary>
    [OptionDisplay("查询接口最大重试次数")]
    public int QueryMaxTimes { get; set; } = 300;

    /// <summary>
    /// 查询接口重试间隔(毫秒)
    /// </summary>
    [OptionDisplay("查询接口重试间隔")]
    public int Interval { get; set; } = 1000;
}
