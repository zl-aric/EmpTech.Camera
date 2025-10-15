using System;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class FinishedViewModel : ViewModelBase
{
    private DispatcherTimer? _timer;

    public FinishedViewModel()
    {
    }

    public FinishedViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        IDialogService dialogService,
        ILogger<FinishedViewModel> logger) :
        base(navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
    }

    protected override Task OnAttachedToVisualTree()
    {
        StartCountdown();
        return Task.CompletedTask;
    }

    protected override Task OnDetachedFromVisualTree()
    {
        _timer?.Stop();
        _timer = null;
        return Task.CompletedTask;
    }

    [RelayCommand]
    protected void BackHome()
    {
        SyncActivityContext();
        GoHome();
    }

    [ObservableProperty] private string btnContent;

    private void StartCountdown()
    {
        CanNextStep = false;
        var countdown = 5;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };

        _timer.Tick += (sender, e) =>
        {
            countdown--;
            var readText = GetLocalizedString("Button.BackHome");
            BtnContent = $"{readText} ({countdown}s)";

            if (countdown > 0) return;
            _timer.Stop();
            BtnContent = readText;
            GoHome();
        };

        _timer.Start();
        var initialText = GetLocalizedString("Button.BackHome");
        BtnContent = $"{initialText} ({countdown}s)";
    }
}