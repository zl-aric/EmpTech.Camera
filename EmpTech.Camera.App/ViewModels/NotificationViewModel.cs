using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Controls;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Core.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;
using System.Threading.Tasks;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.App.Timer;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.ViewModels;

public partial class NotificationViewModel : ViewModelBase
{
    private MessengerCountdownTimer? _timer;
    private readonly IOptionsMonitor<TakePhotoOption>? _option;


    public NotificationViewModel()
    {
    }

    public NotificationViewModel(INavigationService navigationService,
        IDialogService dialogService,
        ILocalizationService localizationService,
        IAudioService audioService,
        IOptionsMonitor<TakePhotoOption> option,
        IOptionsMonitor<GeneralOption> generalOption,
        FlowData flowData,
        ILogger<NotificationViewModel> logger)
        : base(generalOption, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        this._option = option;
        // 根据 FlowData 初始化 Tip
        Tip = new TipViewModel
        {
            Age = flowData.Age,
            Sex = flowData.Sex
        };
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
        _timer?.Stop();
        _timer = null;
    }

    protected override Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("请您仔细阅读照相须知");
        StartCountdown();
        return Task.CompletedTask;
    }

    [ObservableProperty] private TipViewModel tip;
    [ObservableProperty] private string buttonReadContent = string.Empty;

    protected override void OnLocalizationChanged(object sender, CultureInfo culture)
    {
        base.OnLocalizationChanged(sender, culture);
        // 更新按钮文本
        if (CanNextStep)
        {
            ButtonReadContent = GetLocalizedString("Button.Read");
        }
    }

    private void StartCountdown()
    {
        CanNextStep = false;
        var countdown = 5;
        if (this._option != null)
            countdown = this._option.CurrentValue.TipReadTime;

        _timer = new MessengerCountdownTimer(countdown);

        _timer.Tick += async (sender, remaining) =>
        {
            EmpTechUnity.RunOnUIThread(() =>
            {
                var readText = GetLocalizedString("Button.Read");
                ButtonReadContent = $"{readText} ({remaining}s)";
            });
        };
        _timer.Expired += (_, _) =>
        {
            EmpTechUnity.RunOnUIThread(() =>
            {
                var readText = GetLocalizedString("Button.Read");
                ButtonReadContent = readText;
                CanNextStep = true;
            });
            if (this._option is not
                { CurrentValue: { AutoSkipEnabled: true } }) return;
            NextStepCommand.Execute(typeof(PhotographViewModel));
        };

        _timer.Start();
        EmpTechUnity.RunOnUIThread(() =>
        {
            var initialText = GetLocalizedString("Button.Read");
            ButtonReadContent = $"{initialText} ({countdown}s)";
        });
    }
}

public class TipViewModel
{
    public int? Age { get; set; }
    public SexType? Sex { get; set; }
}

public class TipDataTemplateSelector : IDataTemplate
{
    public Control? Build(object? param)
    {
        if (param is not TipViewModel tip)
            return new WomenTipControl { Width = 860 };

        if (tip.Age.HasValue)
        {
            // 年龄小于10岁返回儿童控件
            if (tip.Age < 10)
            {
                return new ChildTipControl { Width = 860 };
            }

            // 年龄≥10岁，根据性别判断
            if (tip.Sex == SexType.Man)
            {
                return new ManTipControl { Width = 860 };
            }
        }

        // 默认情况下都返回 WomenTipControl
        // 包括：Age为空、Age≥10岁且Sex不是Man、Sex为Women等情况
        return new WomenTipControl { Width = 860 };
    }

    public bool Match(object? data) => data is TipViewModel;
}