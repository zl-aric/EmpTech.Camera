using System;
using System.Globalization;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class NotificationViewModel : ViewModelBase
{
    public NotificationViewModel()
    {
        StartCountdown();
    }

    public NotificationViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData)
        : base(navigationService, localizationService, audioService, flowData)
    {
        StartCountdown();
    }

    [ObservableProperty] private string buttonReadedContent = string.Empty;

    protected override void OnLocalizationChanged(object sender, CultureInfo culture)
    {
        base.OnLocalizationChanged(sender, culture);
        // 更新按钮文本
        if (CanNextStep)
        {
            ButtonReadedContent = GetLocalizedString("Button.Read");
        }
    }

    private void StartCountdown()
    {
        CanNextStep = false;
        var countdown = 5;

        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };

        timer.Tick += (sender, e) =>
        {
            countdown--;
            var readedText = GetLocalizedString("Button.Read");
            ButtonReadedContent = $"{readedText} ({countdown}s)";

            if (countdown > 0) return;
            timer.Stop();
            ButtonReadedContent = readedText;
            CanNextStep = true;
        };

        timer.Start();
        var initialText = GetLocalizedString("Button.Read");
        ButtonReadedContent = $"{initialText} ({countdown}s)";
    }
}