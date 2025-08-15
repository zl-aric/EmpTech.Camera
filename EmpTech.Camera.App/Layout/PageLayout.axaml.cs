using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;

namespace EmpTech.Camera.App.Layout;

public class PageLayout : TemplatedControl
{
    // 定义可绑定的依赖属性
    public static readonly StyledProperty<object> HeaderContentProperty =
        AvaloniaProperty.Register<PageLayout, object>(nameof(HeaderContent));

    public static readonly StyledProperty<object> TitleContentProperty =
        AvaloniaProperty.Register<PageLayout, object>(nameof(TitleContent));

    public static readonly StyledProperty<object> MainRightContentProperty =
        AvaloniaProperty.Register<PageLayout, object>(nameof(MainRightContent));

    public static readonly StyledProperty<object?> MainContentProperty =
        AvaloniaProperty.Register<PageLayout, object?>(nameof(MainContent));

    public static readonly StyledProperty<object> ActionContentProperty =
        AvaloniaProperty.Register<PageLayout, object>(nameof(ActionContent));

    public static readonly StyledProperty<object> FooterContentProperty =
        AvaloniaProperty.Register<PageLayout, object>(nameof(FooterContent));

    public static readonly StyledProperty<bool> ShowHeaderProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowHeader), true);

    public static readonly StyledProperty<bool> ShowTitleProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowTitle), true);

    public static readonly StyledProperty<string> MainTextProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(MainText), "请根据图示，将您的居民二代身份证放置在身份证读取处");

    public static readonly StyledProperty<double> MainTextFontSizeProperty =
        AvaloniaProperty.Register<PageLayout, double>(nameof(MainTextFontSize), 26);

    public static readonly StyledProperty<bool> ShowActionProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowAction), true);

    public static readonly StyledProperty<bool> ShowFooterProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowFooter), true);

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(Title), "一级标题");

    public static readonly StyledProperty<string> SubTitleProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(SubTitle), "二级标题");

    public static readonly StyledProperty<IImage?> LogoProperty =
        AvaloniaProperty.Register<PageLayout, IImage?>(nameof(SubTitle));

    public static readonly StyledProperty<string> FooterTextProperty =
        AvaloniaProperty.Register<PageLayout, string>(nameof(FooterText), "深圳市雄帝科技股份有限公司");

    public static readonly StyledProperty<ICommand> PreStepCommandProperty =
        AvaloniaProperty.Register<PageLayout, ICommand>(nameof(PreStepCommand));

    public static readonly StyledProperty<bool> ShowPreStepProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowPreStep), true);


    public static readonly StyledProperty<ICommand> CancelCommandProperty =
        AvaloniaProperty.Register<PageLayout, ICommand>(nameof(CancelCommand));

    public static readonly StyledProperty<bool> ShowCancelProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowCancel), true);

    public static readonly StyledProperty<ICommand> NextStepCommandProperty =
        AvaloniaProperty.Register<PageLayout, ICommand>(nameof(NextStepCommand));

    public static readonly StyledProperty<bool> ShowNextStepProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowNextStep), true);

    public static readonly StyledProperty<int> CountdownProperty =
        AvaloniaProperty.Register<PageLayout, int>(nameof(Countdown), 180);

    public static readonly StyledProperty<bool> ShowCountdownProperty =
        AvaloniaProperty.Register<PageLayout, bool>(nameof(ShowCountdown), true);


    public static readonly StyledProperty<object?> PreStepCommandParameterProperty =
        AvaloniaProperty.Register<PageLayout, object?>(nameof(PreStepCommandParameter));

    public static readonly StyledProperty<object?> CancelCommandParameterProperty =
        AvaloniaProperty.Register<PageLayout, object?>(nameof(CancelCommandParameter));

    public static readonly StyledProperty<object?> NextStepCommandParameterProperty =
        AvaloniaProperty.Register<PageLayout, object?>(nameof(NextStepCommandParameter));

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

    public string MainText
    {
        get => GetValue(MainTextProperty);
        set => SetValue(MainTextProperty, value);
    }

    public double MainTextFontSize
    {
        get => GetValue(MainTextFontSizeProperty);
        set => SetValue(MainTextFontSizeProperty, value);
    }

    public bool ShowPreStep
    {
        get => GetValue(ShowPreStepProperty);
        set => SetValue(ShowPreStepProperty, value);
    }

    public bool ShowCancel
    {
        get => GetValue(ShowCancelProperty);
        set => SetValue(ShowCancelProperty, value);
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

    public object? CancelCommandParameter
    {
        get => GetValue(CancelCommandParameterProperty);
        set => SetValue(CancelCommandParameterProperty, value);
    }

    public object? NextStepCommandParameter
    {
        get => GetValue(NextStepCommandParameterProperty);
        set => SetValue(NextStepCommandParameterProperty, value);
    }

    public ICommand CancelCommand
    {
        get => GetValue(CancelCommandProperty);
        set => SetValue(CancelCommandProperty, value);
    }

    public ICommand NextStepCommand
    {
        get => GetValue(NextStepCommandProperty);
        set => SetValue(NextStepCommandProperty, value);
    }

    public string FooterText
    {
        get => GetValue(FooterTextProperty);
        set => SetValue(FooterTextProperty, value);
    }

    public IImage? Logo
    {
        get => GetValue(LogoProperty);
        set => SetValue(LogoProperty, value);
    }

    public object HeaderContent
    {
        get => GetValue(HeaderContentProperty);
        set => SetValue(HeaderContentProperty, value);
    }

    public string SubTitle
    {
        get => GetValue(SubTitleProperty);
        set => SetValue(SubTitleProperty, value);
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public object TitleContent
    {
        get => GetValue(TitleContentProperty);
        set => SetValue(TitleContentProperty, value);
    }

    /// <summary>
    /// MainContent 将会覆盖 MainRightContent ，MainText
    /// </summary>
    public object? MainContent
    {
        get => GetValue(MainContentProperty);
        set => SetValue(MainContentProperty, value);
    }

    public object MainRightContent
    {
        get => GetValue(MainRightContentProperty);
        set => SetValue(MainRightContentProperty, value);
    }

    public object ActionContent
    {
        get => GetValue(ActionContentProperty);
        set => SetValue(ActionContentProperty, value);
    }

    public object FooterContent
    {
        get => GetValue(FooterContentProperty);
        set => SetValue(FooterContentProperty, value);
    }

    public bool ShowHeader
    {
        get => GetValue(ShowHeaderProperty);
        set => SetValue(ShowHeaderProperty, value);
    }

    public bool ShowTitle
    {
        get => GetValue(ShowTitleProperty);
        set => SetValue(ShowTitleProperty, value);
    }

    public bool ShowAction
    {
        get => GetValue(ShowActionProperty);
        set => SetValue(ShowActionProperty, value);
    }

    public bool ShowFooter
    {
        get => GetValue(ShowFooterProperty);
        set => SetValue(ShowFooterProperty, value);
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
}