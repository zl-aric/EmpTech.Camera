﻿﻿﻿using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Linq;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Services.Localization;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Controls;

public partial class LanguageSelector : UserControl
{
    private readonly ILanguageService? _languageService;
    
    public LanguageSelector()
    {
        InitializeComponent();
        
        // 获取语言服务
        _languageService = App.Services?.GetService<ILanguageService>();
        
        if (_languageService != null)
        {
            InitializeLanguages();
            _languageService.LanguageChanged += OnLanguageServiceChanged;
        }
    }
    
    private void InitializeLanguages()
    {
        if (_languageService == null) return;
        
        // 设置可用语言列表
        var languageItems = new List<LanguageItem>
        {
            new LanguageItem("zh", "中文", "中文"),
            new LanguageItem("en", "English", "English")
        };
        
        Languages = languageItems;
        
        // 设置当前选中的语言
        var currentCulture = _languageService.CurrentCulture;
        SelectedLanguage = languageItems.FirstOrDefault(x => 
            x.Key == currentCulture.Name || 
            x.Key == currentCulture.TwoLetterISOLanguageName);
    }
    
    private void OnLanguageServiceChanged(object sender, CultureInfo culture)
    {
        if (Languages is IEnumerable<LanguageItem> items)
        {
            SelectedLanguage = items.FirstOrDefault(x => 
                x.Key == culture.Name || 
                x.Key == culture.TwoLetterISOLanguageName);
        }
    }

    // 语言集合
    public static readonly StyledProperty<IEnumerable?> LanguagesProperty =
        AvaloniaProperty.Register<LanguageSelector, IEnumerable?>(nameof(Languages));

    public IEnumerable? Languages
    {
        get => GetValue(LanguagesProperty);
        set => SetValue(LanguagesProperty, value);
    }

    // 当前选中的语言
    public static readonly StyledProperty<object?> SelectedLanguageProperty =
        AvaloniaProperty.Register<LanguageSelector, object?>(nameof(SelectedLanguage));

    public object? SelectedLanguage
    {
        get => GetValue(SelectedLanguageProperty);
        set => SetValue(SelectedLanguageProperty, value);
    }
    
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        
        if (change.Property == SelectedLanguageProperty && 
            change.NewValue is LanguageItem selectedItem &&
            _languageService != null)
        {
            try
            {
                _languageService.ChangeLanguage(selectedItem.Key);
            }
            catch (System.Exception ex)
            {
                // 记录错误但不中断用户操作
                System.Diagnostics.Debug.WriteLine($"Failed to change language: {ex.Message}");
            }
        }
    }
}