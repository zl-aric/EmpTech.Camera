using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace EmpTech.Camera.App.Controls;

public partial class LanguageSelector : UserControl
{
    public LanguageSelector()
    {
        InitializeComponent();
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
}