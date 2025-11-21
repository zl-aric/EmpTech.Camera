using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Timer;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.ViewModels;

public partial class FinishedViewModel : ViewModelBase
{
    private MessengerCountdownTimer? _timer;

    public FinishedViewModel()
    {
    }

    public FinishedViewModel(IServiceProvider provider) : base(provider)
    {
    }

    protected override Task OnLoaded()
    {
        AudioService?.PlayAsync("完成拍照提示");
        StartCountdown();
        return Task.CompletedTask;
    }

    protected override async Task OnPageClosingAsync()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
        _timer?.Stop();
        _timer = null;
    }

    [RelayCommand]
    protected async Task BackHome()
    {
        SyncActivityContext();
        await BusinessFlowService!.FinishFlowAsync(this.FlowData!.FlowId!.Value);
        NavigationService!.FinishCurrentFlow();
        await GoHomeAsync();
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
                BtnContent = string.Format(readText, remaining);
            });
        };
        _timer.Expired += async (_, _) =>
        {
            SyncActivityContext();
            EmpTechUnity.RunOnUIThread(() =>
            {
                var readText = GetLocalizedString("Button.BackHome");
                BtnContent = readText;
            });
            await BusinessFlowService!.FinishFlowAsync(this.FlowData!.FlowId!.Value);
            NavigationService!.FinishCurrentFlow();
            await GoHomeAsync();
        };

        _timer.Start();
        EmpTechUnity.RunOnUIThread(() =>
        {
            var initialText = GetLocalizedString("Button.BackHome2");
            BtnContent = string.Format(initialText, countdown);
        });
    }
}