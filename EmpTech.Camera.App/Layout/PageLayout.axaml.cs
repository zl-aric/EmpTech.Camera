using System;
using System.Reflection;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Threading;
using EmpTech.Camera.App.Enums;

namespace EmpTech.Camera.App.Layout;

public class PageLayout : TemplatedControl
{
    private DispatcherTimer? _timer;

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

    public string SDKVersion
    {
        get
        {
            var assembly = Assembly.GetEntryAssembly() ?? Application.Current?.GetType().Assembly;
            var version = assembly?.GetName().Version ?? new Version(1, 0, 0);
            return $"(V:{version.ToString()})";
        }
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

    public ICommand CancelCommand
    {
        get => GetValue(CancelCommandProperty);
        set => SetValue(CancelCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> CancelCommandProperty =
        AvaloniaProperty.Register<PageLayout, ICommand>(nameof(CancelCommand));

    public object? CancelCommandParameter
    {
        get => GetValue(CancelCommandParameterProperty);
        set => SetValue(CancelCommandParameterProperty, value);
    }

    public static readonly StyledProperty<object?> CancelCommandParameterProperty =
        AvaloniaProperty.Register<PageLayout, object?>(nameof(CancelCommandParameter));

    public bool ShowCancel
    {
        get => GetValue(ShowCancelProperty);
        set => SetValue(ShowCancelProperty, value);
    }

    public static readonly StyledProperty<bool> ShowCancelProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowCancel), true);

    public string CancelText
    {
        get => GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    public static readonly StyledProperty<string> CancelTextProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(CancelText), "取消按钮");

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
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += (s, e) =>
        {
            if (this.Countdown > 0)
            {
                this.Countdown--;
            }
            else
            {
                _timer?.Stop();
                CancelCommand?.Execute(CancelCommandParameter);
            }
        };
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