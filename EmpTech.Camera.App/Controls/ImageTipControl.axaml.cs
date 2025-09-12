using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace EmpTech.Camera.App.Controls;

public partial class ImageTipControl : UserControl
{
    public ImageTipControl()
    {
        InitializeComponent();
    }

    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<ImageTipControl, string?>(nameof(Text), "面部油光");

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static readonly StyledProperty<string?> ImagePathProperty =
        AvaloniaProperty.Register<ImageTipControl, string?>(nameof(ImagePath),"avares://EmpTech.Camera.App/Assets/Hint/Man/Tip1.png");

    public string? ImagePath
    {
        get => GetValue(ImagePathProperty);
        set => SetValue(ImagePathProperty, value);
    }
}