using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Timer;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Layout;

public class PageLayout : TemplatedControl
{
    private MessengerCountdownTimer? _timer;

    #region 视觉树 附件和分离命令

    public static readonly StyledProperty<ICommand?> AttachedToVisualTreeCommandProperty =
        AvaloniaProperty.Register<PageLayout, ICommand?>(nameof(AttachedToVisualTreeCommand));

    public ICommand? AttachedToVisualTreeCommand
    {
        get => GetValue(AttachedToVisualTreeCommandProperty);
        set => SetValue(AttachedToVisualTreeCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand?> DetachedFromVisualTreeCommandProperty =
        AvaloniaProperty.Register<PageLayout, ICommand?>(nameof(DetachedFromVisualTreeCommand));

    public static readonly StyledProperty<bool> ShowSDKVersionProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowSDKVersion), true);

    public bool ShowSDKVersion
    {
        get => GetValue(ShowSDKVersionProperty);
        set => SetValue(ShowSDKVersionProperty, value);
    }

    public static readonly StyledProperty<string?> SDKVersionProperty =
        AvaloniaProperty.Register<PageLayout, string?>(nameof(SDKVersion));

    public string? SDKVersion
    {
        get => GetValue(SDKVersionProperty);
        set => SetValue(SDKVersionProperty, value);
    }

    public ICommand? DetachedFromVisualTreeCommand
    {
        get => GetValue(DetachedFromVisualTreeCommandProperty);
        set => SetValue(DetachedFromVisualTreeCommandProperty, value);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (ShowCountdown)
            StartCountdown();
        AttachedToVisualTreeCommand?.Execute(null);
    }
    
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _timer?.Stop();
        _timer = null;
        DetachedFromVisualTreeCommand?.Execute(null);
    }

    #endregion

    #region Header部分

    public static readonly StyledProperty<object> HeaderContentProperty =
        AvaloniaProperty.Register<PageLayout, object>(nameof(HeaderContent));

    public object HeaderContent
    {
        get => GetValue(HeaderContentProperty);
        set => SetValue(HeaderContentProperty, value);
    }

    public static readonly StyledProperty<bool> ShowHeaderProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowHeader), true);

    public bool ShowHeader
    {
        get => GetValue(ShowHeaderProperty);
        set => SetValue(ShowHeaderProperty, value);
    }

    public static readonly StyledProperty<IImage?> LogoProperty =
        AvaloniaProperty.Register<PageLayout, IImage?>(nameof(Logo));

    public IImage? Logo
    {
        get => GetValue(LogoProperty);
        set => SetValue(LogoProperty, value);
    }

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(Title), "系统标题");

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    #region 手动取消办理

    public ICommand ManualCancelCommand
    {
        get => GetValue(ManualCancelCommandProperty);
        set => SetValue(ManualCancelCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> ManualCancelCommandProperty =
        AvaloniaProperty.Register<PageLayout, ICommand>(nameof(ManualCancelCommand));

    public object? ManualCancelCommandParameter
    {
        get => GetValue(ManualCancelCommandParameterProperty);
        set => SetValue(ManualCancelCommandParameterProperty, value);
    }

    public static readonly StyledProperty<object?> ManualCancelCommandParameterProperty =
        AvaloniaProperty.Register<PageLayout, object?>(nameof(ManualCancelCommandParameter));

    public bool ShowManualCancel
    {
        get => GetValue(ShowManualCancelProperty);
        set => SetValue(ShowManualCancelProperty, value);
    }

    public static readonly StyledProperty<bool> ShowManualCancelProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowManualCancel), true);

    public string ManualCancelText
    {
        get => GetValue(ManualCancelTextProperty);
        set => SetValue(ManualCancelTextProperty, value);
    }

    public static readonly StyledProperty<string> ManualCancelTextProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(ManualCancelText), "取消按钮");

    #endregion

    #region 自动取消办理 用于倒计时结束后

    public ICommand AutoCancelCommand
    {
        get => GetValue(AutoCancelCommandProperty);
        set => SetValue(AutoCancelCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> AutoCancelCommandProperty =
        AvaloniaProperty.Register<PageLayout, ICommand>(nameof(AutoCancelCommand));

    public object? AutoCancelCommandParameter
    {
        get => GetValue(AutoCancelCommandParameterProperty);
        set => SetValue(AutoCancelCommandParameterProperty, value);
    }

    public static readonly StyledProperty<object?> AutoCancelCommandParameterProperty =
        AvaloniaProperty.Register<PageLayout, object?>(nameof(AutoCancelCommandParameter));

    #endregion

    #endregion

    #region Footer部分

    public static readonly StyledProperty<object> FooterContentProperty =
        AvaloniaProperty.Register<PageLayout, object>(nameof(FooterContent));

    public object FooterContent
    {
        get => GetValue(FooterContentProperty);
        set => SetValue(FooterContentProperty, value);
    }

    public static readonly StyledProperty<bool> ShowFooterProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowFooter), true);

    public bool ShowFooter
    {
        get => GetValue(ShowFooterProperty);
        set => SetValue(ShowFooterProperty, value);
    }

    #endregion

    #region Body部分

    public static readonly StyledProperty<object?> BodyContentProperty =
        AvaloniaProperty.Register<PageLayout, object?>(nameof(BodyContent));

    public object? BodyContent
    {
        get => GetValue(BodyContentProperty);
        set => SetValue(BodyContentProperty, value);
    }

    #endregion

    #region Body-Header部分

    public static readonly StyledProperty<object> SubHeaderContentProperty =
        AvaloniaProperty.Register<PageLayout, object>(nameof(SubHeaderContent), "请仔细阅读以下照相须知");

    public object SubHeaderContent
    {
        get => GetValue(SubHeaderContentProperty);
        set => SetValue(SubHeaderContentProperty, value);
    }

    public static readonly StyledProperty<string> SubHeaderPrefixTextProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(SubHeaderPrefixText), "张*阳");

    public string SubHeaderPrefixText
    {
        get => GetValue(SubHeaderPrefixTextProperty);
        set => SetValue(SubHeaderPrefixTextProperty, value);
    }

    public static readonly StyledProperty<bool> ShowSubHeaderPrefixTextProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowSubHeaderPrefixText), true);

    public bool ShowSubHeaderPrefixText
    {
        get => GetValue(ShowSubHeaderPrefixTextProperty);
        set => SetValue(ShowSubHeaderPrefixTextProperty, value);
    }

    public static readonly StyledProperty<SubHeaderTextState> SubHeaderTextStateProperty =
        AvaloniaProperty.Register<PageLayout, SubHeaderTextState>(nameof(SubHeaderTextState));

    public SubHeaderTextState SubHeaderTextState
    {
        get => GetValue(SubHeaderTextStateProperty);
        set => SetValue(SubHeaderTextStateProperty, value);
    }

    public static readonly StyledProperty<string> SubHeaderTextProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(SubHeaderText), "请仔细阅读以下照相须知");

    public string SubHeaderText
    {
        get => GetValue(SubHeaderTextProperty);
        set => SetValue(SubHeaderTextProperty, value);
    }

    public static readonly StyledProperty<bool> ShowSubHeaderTextProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowSubHeaderText), true);

    public bool ShowSubHeaderText
    {
        get => GetValue(ShowSubHeaderTextProperty);
        set => SetValue(ShowSubHeaderTextProperty, value);
    }

    public static readonly StyledProperty<string> SubHeaderTipProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(SubHeaderTip), "432524*******0616");

    public string SubHeaderTip
    {
        get => GetValue(SubHeaderTipProperty);
        set => SetValue(SubHeaderTipProperty, value);
    }

    public static readonly StyledProperty<bool> ShowSubHeaderTipProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowSubHeaderTip), true);

    public bool ShowSubHeaderTip
    {
        get => GetValue(ShowSubHeaderTipProperty);
        set => SetValue(ShowSubHeaderTipProperty, value);
    }

    public static readonly StyledProperty<int> CountdownProperty =
        AvaloniaProperty.Register<PageLayout, int>(nameof(Countdown), 180);

    public static readonly StyledProperty<bool> ShowCountdownProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowCountdown), true);

    public int Countdown
    {
        get => GetValue(CountdownProperty);
        set => SetValue(CountdownProperty, value);
    }

    public bool ShowCountdown
    {
        get => GetValue(ShowCountdownProperty);
        set => SetValue(ShowCountdownProperty, value);
    }

    /// <summary>
    /// 倒计时结束，自动调用取消指令
    /// </summary>
    private void StartCountdown()
    {
        _timer = new MessengerCountdownTimer(this.Countdown);
        _timer.Tick += (_, remaining) => { EmpTechUnity.RunOnUIThread(() => { Countdown = remaining; }); };
        _timer.Expired += (_, _) => { AutoCancelCommand?.Execute(AutoCancelCommandParameter); };
        _timer.Start();
    }

    #endregion

    #region Body-Content部分

    public static readonly StyledProperty<object> SubBodyContentProperty =
        AvaloniaProperty.Register<PageLayout, object>(nameof(SubBodyContent));

    public object SubBodyContent
    {
        get => GetValue(SubBodyContentProperty);
        set => SetValue(SubBodyContentProperty, value);
    }

    #endregion

    #region Body-Action部分

    public static readonly StyledProperty<object> BodyActionContentProperty =
        AvaloniaProperty.Register<PageLayout, object>(nameof(BodyActionContent));

    public object BodyActionContent
    {
        get => GetValue(BodyActionContentProperty);
        set => SetValue(BodyActionContentProperty, value);
    }

    public static readonly StyledProperty<bool> ShowBodyActionProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowBodyAction), true);

    public bool ShowBodyAction
    {
        get => GetValue(ShowBodyActionProperty);
        set => SetValue(ShowBodyActionProperty, value);
    }


    public static readonly StyledProperty<ICommand> PreStepCommandProperty =
        AvaloniaProperty.Register<PageLayout, ICommand>(nameof(PreStepCommand));

    public static readonly StyledProperty<bool> ShowPreStepProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowPreStep), true);

    public static readonly StyledProperty<ICommand> NextStepCommandProperty =
        AvaloniaProperty.Register<PageLayout, ICommand>(nameof(NextStepCommand));

    public static readonly StyledProperty<bool> ShowNextStepProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowNextStep), true);


    public static readonly StyledProperty<object?> PreStepCommandParameterProperty =
        AvaloniaProperty.Register<PageLayout, object?>(nameof(PreStepCommandParameter));


    public static readonly StyledProperty<object?> NextStepCommandParameterProperty =
        AvaloniaProperty.Register<PageLayout, object?>(nameof(NextStepCommandParameter));


    public bool ShowPreStep
    {
        get => GetValue(ShowPreStepProperty);
        set => SetValue(ShowPreStepProperty, value);
    }

    public bool ShowNextStep
    {
        get => GetValue(ShowNextStepProperty);
        set => SetValue(ShowNextStepProperty, value);
    }

    public ICommand PreStepCommand
    {
        get => GetValue(PreStepCommandProperty);
        set => SetValue(PreStepCommandProperty, value);
    }

    public object? PreStepCommandParameter
    {
        get => GetValue(PreStepCommandParameterProperty);
        set => SetValue(PreStepCommandParameterProperty, value);
    }


    public object? NextStepCommandParameter
    {
        get => GetValue(NextStepCommandParameterProperty);
        set => SetValue(NextStepCommandParameterProperty, value);
    }


    public ICommand NextStepCommand
    {
        get => GetValue(NextStepCommandProperty);
        set => SetValue(NextStepCommandProperty, value);
    }


    public string PreStepText
    {
        get => GetValue(PreStepTextProperty);
        set => SetValue(PreStepTextProperty, value);
    }

    public static readonly StyledProperty<string> PreStepTextProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(PreStepText), "上一步按钮");

    public string NextStepText
    {
        get => GetValue(NextStepTextProperty);
        set => SetValue(NextStepTextProperty, value);
    }

    public static readonly StyledProperty<string> NextStepTextProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(NextStepText), "下一步按钮");

    #endregion
}