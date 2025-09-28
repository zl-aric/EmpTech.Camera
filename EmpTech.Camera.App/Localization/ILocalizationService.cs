using System;
using System.Collections.Generic;
using System.Globalization;

namespace EmpTech.Camera.App.Localization;

public interface ILocalizationService
{
    string GetString(string key);
    string GetString(string key, params object[] args);
    
    string GetErrorString(string key);
    
    string GetErrorString(string key, params object[] args);
    
    void ChangeLanguage(CultureInfo culture);
    void ChangeLanguage(string cultureName);
    CultureInfo CurrentCulture { get; }
    IEnumerable<CultureInfo> AvailableLanguages { get; }
    bool IsLanguageSupported(string cultureName);
    void InvalidateCache();
    event EventHandler<CultureInfo> LanguageChanged;
    
    // 新增方法用于本地化文本编辑功能
    void UpdateString(CultureInfo culture, string key, string value);
    void SaveLanguageFile(CultureInfo culture);
    Dictionary<string, string> GetLanguageData(CultureInfo culture);
}