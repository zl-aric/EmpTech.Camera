using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;
using Newtonsoft.Json;

namespace EmpTech.QualityValidate.Plugins.XDJiangXi;

/// <summary>
/// 江西雄帝质检平台配置项（含一窗通拍YCTP配置）
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoQualityValidate/XDJiangXi.json";
    /// <summary>
    /// 雄帝地址信息
    /// </summary>
    [OptionDisplay("雄帝地址信息")]
    public string Url { get; set; }

    /// <summary>
    /// 登录用户名
    /// </summary>
    [OptionDisplay("用户名")]
    public string UserName { get; set; }

    /// <summary>
    /// 登录密码
    /// </summary>
    [OptionDisplay("密码")]
    public string Password { get; set; }

    /// <summary>
    /// 出入境白底-策略ID
    /// </summary>
    [OptionDisplay("出入境白底-策略ID")]
    public int ExitAndEntryStrategyID { get; set; }

    /// <summary>
    /// 出入境蓝底-策略ID
    /// </summary>
    [OptionDisplay("出入境蓝底-策略ID")]
    public int ExitAndEntryBlueStrategyID { get; set; }

    /// <summary>
    /// 身份证(户政)-策略ID
    /// </summary>
    [OptionDisplay("身份证-策略ID")]
    public int IdCardStrategyID { get; set; }

    /// <summary>
    /// 驾驶证(交管)-策略ID
    /// </summary>
    [OptionDisplay("驾驶证-策略ID")]
    public int DriverLicenseStrategyID { get; set; }

    /// <summary>
    /// 港澳台回乡证-策略ID
    /// </summary>
    [OptionDisplay("回乡证-策略ID")]
    public int ReentryPermitStrategyID { get; set; }

    /// <summary>
    /// 港澳台回乡证 是否需要特检
    /// </summary>
    [OptionDisplay("回乡证-启用特检")]
    public bool ReentryPermitIsSpecial { get; set; }

    /// <summary>
    /// 外国人口岸签证-策略ID
    /// </summary>
    [OptionDisplay("外国人签证-策略ID")]
    public int ForeignerStrategyID { get; set; }

    /// <summary>
    /// 外国人 是否需要特检
    /// </summary>
    [OptionDisplay("外国人签证-启用特检")]
    public bool ForeignerIsSpecial { get; set; }

    /// <summary>
    /// 图片缓存路径
    /// </summary>
    [OptionDisplay("图片缓存目录")]
    public string ImageSaveDirectory { get; set; }

    /// <summary>
    /// 是否允许下载图片
    /// </summary>
    [OptionDisplay("是否允许下载图片")]
    public bool EnableDownload { get; set; }

    /// <summary>
    /// 是否使用平台编号作为照片条码
    /// </summary>
    [OptionDisplay("是否使用平台编号作为照片条码")]
    public bool IsUsePltPhotoCode { get; set; }

    /// <summary>
    /// 不上传母片
    /// </summary>
    [OptionDisplay("不上传母片")]
    public bool IsNotUploadOrig { get; set; }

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
    /// 一窗通拍查询最大重试次数
    /// </summary>
    [OptionDisplay("一窗通拍-查询最大重试次数")]
    public int YctpMaxCheckCount { get; set; } = 30;

    /// <summary>
    /// 一窗通拍上传最大重试次数
    /// </summary>
    [OptionDisplay("一窗通拍-上传最大重试次数")]
    public int YctpMaxRetryCount { get; set; } = 5;

    #endregion
}
