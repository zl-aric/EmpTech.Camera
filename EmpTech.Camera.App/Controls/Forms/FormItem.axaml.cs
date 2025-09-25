using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Metadata;

namespace EmpTech.Camera.App.Controls.Forms;

public class FormItem : TemplatedControl
{
    // Label 文本
    public static readonly StyledProperty<string> LabelProperty =
        AvaloniaProperty.Register<FormItem, string>(nameof(Label));

    public string Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    // 是否显示 Label
    public static readonly StyledProperty<bool> ShowLabelProperty =
        AvaloniaProperty.Register<FormItem, bool>(nameof(ShowLabel), true);

    public bool ShowLabel
    {
        get => GetValue(ShowLabelProperty);
        set => SetValue(ShowLabelProperty, value);
    }


    // Content 内容
    public static readonly StyledProperty<object?> ContentProperty =
        AvaloniaProperty.Register<FormItem, object?>(nameof(Content));

    [Content]
    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    // 一般提示
    public static readonly StyledProperty<string?> TipProperty =
        AvaloniaProperty.Register<FormItem, string?>(nameof(Tip));

    public string? Tip
    {
        get => GetValue(TipProperty);
        set => SetValue(TipProperty, value);
    }

    // 错误提示
    public static readonly StyledProperty<string?> ErrorMessageProperty =
        AvaloniaProperty.Register<FormItem, string?>(nameof(ErrorMessage));

    public string? ErrorMessage
    {
        get => GetValue(ErrorMessageProperty);
        set => SetValue(ErrorMessageProperty, value);
    }
}