using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;

namespace EmpTech.Camera.App.Models;

public class LocalizationComparisonItem
{
    public LocalizationComparisonItem(string key, string defaultText, string translatedText)
    {
        this.Key = key;
        this.DefaultText = defaultText;
        this.TranslatedText = translatedText;
    }

    public string Key { get; private set; }

    public string DefaultText { get; private set; }

    private string _translatedText;

    public string TranslatedText
    {
        get => _translatedText;
        set
        {
            IsModified = _translatedText != value;
            _translatedText = value;
        }
    }

    public bool IsModified { get; private set; }
}