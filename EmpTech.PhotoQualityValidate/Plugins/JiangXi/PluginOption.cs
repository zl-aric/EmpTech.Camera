using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;
using Newtonsoft.Json;

namespace EmpTech.QualityValidate.Plugins.JiangXi;

/// <summary>
/// 江西一窗通拍(YCTP)质检平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoQualityValidate/XDJiangXi.json";

    #region 一窗通拍(YCTP)配置

    /// <summary>
    /// 一窗通拍SM2公钥
    /// </summary>
    [OptionDisplay("一窗通拍-SM2公钥")]
    public string YctpPublicKey { get; set; }

    /// <summary>
    /// 一窗通拍SM2私钥
    /// </summary>
    [OptionDisplay("一窗通拍-SM2私钥")]
    public string YctpPrivateKey { get; set; }

    /// <summary>
    /// 一窗通拍用户密钥编号
    /// </summary>
    [OptionDisplay("一窗通拍-用户密钥编号")]
    public string YctpUserSecretCode { get; set; }

    /// <summary>
    /// 一窗通拍上传地址
    /// </summary>
    [OptionDisplay("一窗通拍-上传地址")]
    public string YctpUploadUrl { get; set; }

    /// <summary>
    /// 一窗通拍查询地址
    /// </summary>
    [OptionDisplay("一窗通拍-查询地址")]
    public string YctpQueryUrl { get; set; }

    /// <summary>
    /// 一窗通拍机器码
    /// </summary>
    [OptionDisplay("一窗通拍-机器码")]
    public string YctpIpAddress { get; set; }

    /// <summary>
    /// 一窗通拍上传最大重试次数
    /// </summary>
    [OptionDisplay("一窗通拍-上传最大重试次数")]
    public int YctpMaxRetryCount { get; set; } = 5;

    /// <summary>
    /// 一窗通拍上传重试间隔(毫秒)
    /// </summary>
    [OptionDisplay("一窗通拍-上传重试间隔")]
    public int YctpUploadInterval { get; set; } = 1000;

    /// <summary>
    /// 一窗通拍查询最大重试次数
    /// </summary>
    [OptionDisplay("一窗通拍-查询最大重试次数")]
    public int YctpQueryMaxTimes { get; set; } = 30;

    /// <summary>
    /// 一窗通拍查询重试间隔(毫秒)
    /// </summary>
    [OptionDisplay("一窗通拍-查询重试间隔")]
    public int YctpQueryInterval { get; set; } = 1000;

    #endregion
}
