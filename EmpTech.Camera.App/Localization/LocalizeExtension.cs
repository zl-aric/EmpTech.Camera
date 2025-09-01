using System;
using System.ComponentModel;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Markup.Xaml;
using EmpTech.Camera.App.Localization;

namespace EmpTech.Camera.App.Localization;

public class LocalizeExtension : MarkupExtension
{
    public string Key { get; set; }

    public LocalizeExtension()
    {
    }

    public LocalizeExtension(string key)
    {
        Key = key;
    }

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        if (string.IsNullOrEmpty(Key))
            return string.Empty;

        try
        {
            // 获取语言服务
            var languageService = App.Services?.GetService(typeof(ILanguageService)) as ILanguageService;
            if (languageService == null)
                return Key;

            // 创建绑定到语言服务的特殊绑定
            var localizationSource = new LocalizationSource(languageService, Key);
            var binding = new Binding
            {
                Source = localizationSource,
                Path = "Value",
                Mode = BindingMode.OneWay
            };

            return binding;
        }
        catch (Exception)
        {
            return Key;
        }
    }
}

internal class LocalizationSource : INotifyPropertyChanged
{
    private readonly ILanguageService _languageService;
    private readonly string _key;

    public event PropertyChangedEventHandler? PropertyChanged;

    public LocalizationSource(ILanguageService languageService, string key)
    {
        _languageService = languageService;
        _key = key;
        
        // 订阅语言变更事件
        _languageService.LanguageChanged += OnLanguageChanged;
    }

    public string Value => _languageService.GetString(_key);

    private void OnLanguageChanged(object sender, CultureInfo e)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
    }
}