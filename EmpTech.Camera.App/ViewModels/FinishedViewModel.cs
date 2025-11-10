using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.App.Timer;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.App.ViewModels;

public partial class FinishedViewModel : ViewModelBase
{
    private MessengerCountdownTimer? _timer;

    public FinishedViewModel()
    {
    }

    public FinishedViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        IDialogService dialogService,
        IOptionsMonitor<GeneralOption> generalOption,
        ILogger<FinishedViewModel> logger) :
        base(generalOption, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
    }

    protected override Task OnLoaded()
    {
        AudioService?.PlayAsync("完成拍照提示");
        StartCountdown();
        return Task.CompletedTask;
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
        _timer?.Stop();
        _timer = null;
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

        _timer = new MessengerCountdownTimer(countdown);

        _timer.Tick += (_, remaining) =>
        {
            EmpTechUnity.RunOnUIThread(() =>
            {
                var readText = GetLocalizedString("Button.BackHome2");
                BtnContent = string.Format(readText, countdown); 
            });
        };
        _timer.Expired += (_, _) =>
        {
            EmpTechUnity.RunOnUIThread(() =>
            {
                var readText = GetLocalizedString("Button.BackHome");
                BtnContent = readText;
            });
            GoHome();
        };

        _timer.Start();
        EmpTechUnity.RunOnUIThread(() =>
        {
            var initialText = GetLocalizedString("Button.BackHome2");
            BtnContent = string.Format(initialText, countdown); 
        });
    }
}