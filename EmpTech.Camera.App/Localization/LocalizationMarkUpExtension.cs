using System;
using System.ComponentModel;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Markup.Xaml;
using EmpTech.Camera.App.Localization;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Localization;

public class LocalizationMarkUpExtension : MarkupExtension
{
    public string Key { get; set; }

    public LocalizationMarkUpExtension()
    {
    }

    public LocalizationMarkUpExtension(string key)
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
            var languageService = App.Services?.GetService<ILocalizationService>();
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
    private readonly ILocalizationService _localizationService;
    private readonly string _key;

    public event PropertyChangedEventHandler? PropertyChanged;

    public LocalizationSource(ILocalizationService localizationService, string key)
    {
        _localizationService = localizationService;
        _key = key;
        
        // 订阅语言变更事件
        _localizationService.LanguageChanged += OnLocalizationChanged;
    }

    public string Value => _localizationService.GetString(_key);

    private void OnLocalizationChanged(object sender, CultureInfo e)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
    }
}