using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Threading;
using EmpTech.Camera.App.Enums;

namespace EmpTech.Camera.App.Layout;

public class NewPageLayout : TemplatedControl
{
    #region Header部分

    public static readonly StyledProperty<object> HeaderContentProperty =
        AvaloniaProperty.Register<NewPageLayout, object>(nameof(HeaderContent));

    public object HeaderContent
    {
        get => GetValue(HeaderContentProperty);
        set => SetValue(HeaderContentProperty, value);
    }

    public static readonly StyledProperty<bool> ShowHeaderProperty =
        AvaloniaProperty.Register<NewPageLayout, bool>(nameof(ShowHeader), true);

    public bool ShowHeader
    {
        get => GetValue(ShowHeaderProperty);
        set => SetValue(ShowHeaderProperty, value);
    }

    public static readonly StyledProperty<IImage?> LogoProperty =
        AvaloniaProperty.Register<NewPageLayout, IImage?>(nameof(Logo));

    public IImage? Logo
    {
        get => GetValue(LogoProperty);
        set => SetValue(LogoProperty, value);
    }

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<NewPageLayout, string>(nameof(Title), "系统标题");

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
        AvaloniaProperty.Register<NewPageLayout, ICommand>(nameof(CancelCommand));

    public object? CancelCommandParameter
    {
        get => GetValue(CancelCommandParameterProperty);
        set => SetValue(CancelCommandParameterProperty, value);
    }

    public static readonly StyledProperty<object?> CancelCommandParameterProperty =
        AvaloniaProperty.Register<NewPageLayout, object?>(nameof(CancelCommandParameter));

    public bool ShowCancel
    {
        get => GetValue(ShowCancelProperty);
        set => SetValue(ShowCancelProperty, value);
    }

    public static readonly StyledProperty<bool> ShowCancelProperty =
        AvaloniaProperty.Register<NewPageLayout, bool>(nameof(ShowCancel), true);

    public string CancelText
    {
        get => GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    public static readonly StyledProperty<string> CancelTextProperty =
        AvaloniaProperty.Register<NewPageLayout, string>(nameof(ShowCancel), "取消办理");

    
    
    
    #endregion

    #region Footer部分

    public static readonly StyledProperty<object> FooterContentProperty =
        AvaloniaProperty.Register<NewPageLayout, object>(nameof(FooterContent));

    public object FooterContent
    {
        get => GetValue(FooterContentProperty);
        set => SetValue(FooterContentProperty, value);
    }

    public static readonly StyledProperty<bool> ShowFooterProperty =
        AvaloniaProperty.Register<NewPageLayout, bool>(nameof(ShowFooter), true);

    public bool ShowFooter
    {
        get => GetValue(ShowFooterProperty);
        set => SetValue(ShowFooterProperty, value);
    }

    #endregion

    #region Body部分

    public static readonly StyledProperty<object?> BodyContentProperty =
        AvaloniaProperty.Register<NewPageLayout, object?>(nameof(BodyContent));

    public object? BodyContent
    {
        get => GetValue(BodyContentProperty);
        set => SetValue(BodyContentProperty, value);
    }

    #endregion
    
    #region Body-Header部分

    public static readonly StyledProperty<object> SubHeaderContentProperty =
        AvaloniaProperty.Register<NewPageLayout, object>(nameof(SubHeaderContent), "请仔细阅读以下照相须知");

    public object SubHeaderContent
    {
        get => GetValue(SubHeaderContentProperty);
        set => SetValue(SubHeaderContentProperty, value);
    }

    public static readonly StyledProperty<string> SubHeaderPrefixTextProperty =
        AvaloniaProperty.Register<NewPageLayout, string>(nameof(SubHeaderPrefixText), "张*阳");

    public string SubHeaderPrefixText
    {
        get => GetValue(SubHeaderPrefixTextProperty);
        set => SetValue(SubHeaderPrefixTextProperty, value);
    }

    public static readonly StyledProperty<bool> ShowSubHeaderPrefixTextProperty =
        AvaloniaProperty.Register<NewPageLayout, bool>(nameof(ShowSubHeaderPrefixText), true);

    public bool ShowSubHeaderPrefixText
    {
        get => GetValue(ShowSubHeaderPrefixTextProperty);
        set => SetValue(ShowSubHeaderPrefixTextProperty, value);
    }

    public static readonly StyledProperty<SubHeaderTextState> SubHeaderTextStateProperty =
        AvaloniaProperty.Register<NewPageLayout, SubHeaderTextState>(nameof(SubHeaderTextState));

    public SubHeaderTextState SubHeaderTextState
    {
        get => GetValue(SubHeaderTextStateProperty);
        set => SetValue(SubHeaderTextStateProperty, value);
    }

    public static readonly StyledProperty<string> SubHeaderTextProperty =
        AvaloniaProperty.Register<NewPageLayout, string>(nameof(SubHeaderText), "请仔细阅读以下照相须知");

    public string SubHeaderText
    {
        get => GetValue(SubHeaderTextProperty);
        set => SetValue(SubHeaderTextProperty, value);
    }

    public static readonly StyledProperty<string> SubHeaderTipProperty =
        AvaloniaProperty.Register<NewPageLayout, string>(nameof(SubHeaderTip), "432524*******0616");

    public string SubHeaderTip
    {
        get => GetValue(SubHeaderTipProperty);
        set => SetValue(SubHeaderTipProperty, value);
    }

    public static readonly StyledProperty<bool> ShowSubHeaderTipProperty =
        AvaloniaProperty.Register<NewPageLayout, bool>(nameof(ShowSubHeaderTip), true);

    public bool ShowSubHeaderTip
    {
        get => GetValue(ShowSubHeaderTipProperty);
        set => SetValue(ShowSubHeaderTipProperty, value);
    }

    public static readonly StyledProperty<int> CountdownProperty =
        AvaloniaProperty.Register<NewPageLayout, int>(nameof(Countdown), 180);

    public static readonly StyledProperty<bool> ShowCountdownProperty =
        AvaloniaProperty.Register<NewPageLayout, bool>(nameof(ShowCountdown), true);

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
        var _timer = new DispatcherTimer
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

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        //只有在倒计时可用时才会触发
        if (ShowCountdown)
            StartCountdown();
    }

    #endregion

    #region Body-Content部分

    public static readonly StyledProperty<object> SubBodyContentProperty =
        AvaloniaProperty.Register<NewPageLayout, object>(nameof(SubBodyContent));

    public object SubBodyContent
    {
        get => GetValue(SubBodyContentProperty);
        set => SetValue(SubBodyContentProperty, value);
    }

    #endregion

    #region Body-Action部分

    public static readonly StyledProperty<object> BodyActionContentProperty =
        AvaloniaProperty.Register<NewPageLayout, object>(nameof(BodyActionContent));

    public object BodyActionContent
    {
        get => GetValue(BodyActionContentProperty);
        set => SetValue(BodyActionContentProperty, value);
    }

    public static readonly StyledProperty<bool> ShowBodyActionProperty =
        AvaloniaProperty.Register<NewPageLayout, bool>(nameof(ShowBodyAction), true);

    public bool ShowBodyAction
    {
        get => GetValue(ShowBodyActionProperty);
        set => SetValue(ShowBodyActionProperty, value);
    }


    public static readonly StyledProperty<ICommand> PreStepCommandProperty =
        AvaloniaProperty.Register<NewPageLayout, ICommand>(nameof(PreStepCommand));

    public static readonly StyledProperty<bool> ShowPreStepProperty =
        AvaloniaProperty.Register<NewPageLayout, bool>(nameof(ShowPreStep), true);

    public static readonly StyledProperty<ICommand> NextStepCommandProperty =
        AvaloniaProperty.Register<NewPageLayout, ICommand>(nameof(NextStepCommand));

    public static readonly StyledProperty<bool> ShowNextStepProperty =
        AvaloniaProperty.Register<NewPageLayout, bool>(nameof(ShowNextStep), true);


    public static readonly StyledProperty<object?> PreStepCommandParameterProperty =
        AvaloniaProperty.Register<NewPageLayout, object?>(nameof(PreStepCommandParameter));


    public static readonly StyledProperty<object?> NextStepCommandParameterProperty =
        AvaloniaProperty.Register<NewPageLayout, object?>(nameof(NextStepCommandParameter));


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

    #endregion
}