using EmpTech.Core.Option;

namespace EmpTech.PhotoStore.Implementations.ChongQingNew;

/// <summary>
/// 重庆新质检平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    /// <summary>
    /// 地址信息
    /// </summary>
    public string Url { get; set; }
    
    /// <summary>
    /// 查询接口地址
    /// </summary>
    public string QueryUrl { get; set; }

    /// <summary>
    /// 系统分配的用户ID
    /// </summary>
    public string UID { get; set; }

    /// <summary>
    /// 系统分配的终端ID
    /// </summary>
    public string DID { get; set; }

    /// <summary>
    /// 操作秘钥
    /// </summary>
    public string PWD { get; set; }
    
    /// <summary>
    /// 是否可以下载图片
    /// </summary>
    public bool EnableDownloadPhoto { get; set; }
    
    /// <summary>
    /// 图片下载存储位置
    /// </summary>
    public string DownloadPhotoPath { get; set; }

    /// <summary>
    /// 是否保存错误图片
    /// </summary>
    public bool EnableSaveFailedPhoto { get; set; }
}