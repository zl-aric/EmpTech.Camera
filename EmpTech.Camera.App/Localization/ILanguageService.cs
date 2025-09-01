using System;
using System.Collections.Generic;
using System.Globalization;

namespace EmpTech.Camera.App.Localization;

public interface ILanguageService
{
    string GetString(string key);
    string GetString(string key, params object[] args);
    void ChangeLanguage(CultureInfo culture);
    void ChangeLanguage(string cultureName);
    CultureInfo CurrentCulture { get; }
    IEnumerable<CultureInfo> AvailableLanguages { get; }
    bool IsLanguageSupported(string cultureName);
    void InvalidateCache();
    event EventHandler<CultureInfo> LanguageChanged;
}