using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.HTTPUpload;

/// <summary>
/// 通用 HTTP 照片上传插件配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/HTTPUpload.json";

    /// <summary>
    /// 照片上传地址
    /// </summary>
    [OptionDisplay("上传地址")]
    public string Url { get; set; }

    /// <summary>
    /// 目录命名方式（0=默认）
    /// </summary>
    [OptionDisplay("目录命名方式")]
    public int DirType { get; set; }

    /// <summary>
    /// 照片命名方式（0=序列号 2=强制序列号）
    /// </summary>
    [OptionDisplay("照片命名方式")]
    public int PhotoNameType { get; set; }

    /// <summary>
    /// 保存类型
    /// </summary>
    [OptionDisplay("保存类型")]
    public int SaveType { get; set; }

    /// <summary>
    /// 上传照片类型（0=裁切图 1=原图 2=两者）
    /// </summary>
    [OptionDisplay("上传照片类型")]
    public int FileType { get; set; }

    /// <summary>
    /// 是否启用母片上传（"1"=启用）
    /// </summary>
    [OptionDisplay("启用母片上传")]
    public string HasMp { get; set; }

    /// <summary>
    /// 母片上传地址（HasMp==1 时使用）
    /// </summary>
    [OptionDisplay("母片上传地址")]
    public string MpUrl { get; set; }
}
