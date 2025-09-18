using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class FinishedViewModel : ViewModelBase
{
    public FinishedViewModel()
    {
        StartCountdown();
    }

    public FinishedViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData) :
        base(navigationService, localizationService, audioService, flowData)
    {
        StartCountdown();
    }

    [ObservableProperty] private string btnContent;
    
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
            var readText = GetLocalizedString("Button.BackHome");
            BtnContent = $"{readText} ({countdown}s)";

            if (countdown > 0) return;
            timer.Stop();
            BtnContent = readText;
            this.NavigationService?.NavigateTo<BusinessTypeSelectViewModel>();
        };

        timer.Start();
        var initialText = GetLocalizedString("Button.BackHome");
        BtnContent = $"{initialText} ({countdown}s)";
    }
}