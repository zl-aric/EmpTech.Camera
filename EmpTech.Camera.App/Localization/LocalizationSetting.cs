using System.Collections.Generic;

namespace EmpTech.Camera.App.Localization;

public class LocalizationSetting
{
    /// <summary>
    /// 默认语言
    /// </summary>
    public string DefaultCulture { get; set; }

    /// <summary>
    /// 支持的语言
    /// </summary>
    public List<string> SupportedCultures { get; set; }

    /// <summary>
    /// 是否回退到默认语言
    /// </summary>
    public bool FallbackToDefault { get; set; }

    /// <summary>
    /// 缓存是否可用
    /// </summary>
    public bool CacheEnabled { get; set; }
}