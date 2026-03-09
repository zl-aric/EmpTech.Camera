using EmpTech.Core.Option;

namespace EmpTech.PhotoStore.Implementations.XD;

/// <summary>
/// 雄帝质检平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 地址信息
    /// </summary>
    public string Url { get; set; }

    public string UserName { get; set; }

    public string Password { get; set; }

    /// <summary>
    /// 出入境白底-策略ID
    /// </summary>
    public int ExitAndEntryStrategyID { get; set; }

    /// <summary>
    /// 出入境蓝底-策略ID
    /// </summary>
    public int ExitAndEntryBlueStrategyID { get; set; }

    /// <summary>
    /// 身份证(户政)-策略ID
    /// </summary>
    public int IdCardStrategyID { get; set; }

    /// <summary>
    /// 驾驶证(交管)-策略ID
    /// </summary>
    public int DriverLicenseStrategyID { get; set; }

    /// <summary>
    /// 港澳台回乡证-策略ID
    /// </summary>
    public int ReentryPermitStrategyID { get; set; }

    /// <summary>
    /// 港澳台回乡证 是否需要特检
    /// </summary>
    public bool ReentryPermitIsSpecial { get; set; }

    /// <summary>
    /// 外国人口岸签证-策略ID
    /// </summary>
    public int ForeignerStrategyID { get; set; }
    
    /// <summary>
    /// 外国人 是否需要特检
    /// </summary>
    public bool ForeignerIsSpecial { get; set; }

    /// <summary>
    /// 图片缓存路径
    /// </summary>
    public string ImageSaveDirectory { get; set; }
    
    /// <summary>
    /// 是否允许下载图片
    /// </summary>
    public bool EnableDownload { get; set; }

    /// <summary>
    /// 是否使用平台编号作为照片条码
    /// </summary>
    public bool IsUsePltPhotoCode { get; set; }

    /// <summary>
    /// 不上传母片
    /// </summary>
    public bool IsNotUploadOrig { get; set; }
}