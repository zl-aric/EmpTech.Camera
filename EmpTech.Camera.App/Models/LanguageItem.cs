using System.Globalization;

namespace EmpTech.Camera.App.Models;

public class LanguageItem
{
    public CultureInfo Culture { get; set; }
    public string DisplayName { get; set; }
    public string NativeName { get; set; }
    public string Key { get; set; }

    public LanguageItem()
    {
    }

    public LanguageItem(CultureInfo culture)
    {
        Culture = culture;
        DisplayName = culture.DisplayName;
        NativeName = culture.NativeName;
        Key = culture.Name;
    }

    public LanguageItem(string key, string displayName, string nativeName)
    {
        Key = key;
        DisplayName = displayName;
        NativeName = nativeName;
        
        try
        {
            Culture = CultureInfo.GetCultureInfo(key);
        }
        catch (CultureNotFoundException)
        {
            Culture = CultureInfo.InvariantCulture;
        }
    }

    public override string ToString() => NativeName ?? DisplayName ?? Key;

    public override bool Equals(object? obj)
    {
        if (obj is LanguageItem other)
        {
            return Key == other.Key;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return Key?.GetHashCode() ?? 0;
    }
}