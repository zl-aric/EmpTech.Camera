using System;
using Avalonia.Threading;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class InstructionViewModel : ViewModelBase
{
    public InstructionViewModel()
    {
        StartCountdown();
    }

    public InstructionViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData)
        : base(navigationService, localizationService, audioService, flowData)
    {
        StartCountdown();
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

            if (countdown > 0) return;
            timer.Stop();
            CanNextStep = true;
            this.NavigationService.NavigateTo<PhotographViewModel>();
        };

        timer.Start();
    }
}