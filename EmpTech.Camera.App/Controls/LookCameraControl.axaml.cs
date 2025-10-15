using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace EmpTech.Camera.App.Controls;

public partial class LookCameraControl : UserControl
{
    public LookCameraControl()
    {
        InitializeComponent();
    }
    
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<LookCameraControl, string>(nameof(Text));

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }
}