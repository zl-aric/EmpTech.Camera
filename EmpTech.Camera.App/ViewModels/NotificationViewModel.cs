using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Lang;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class NotificationViewModel : ViewModelBase
{
    public NotificationViewModel()
    {
        StartCountdown();
    }

    public NotificationViewModel(INavigationService navigationService, FlowData flowData) : base(navigationService,
        flowData)
    {
        StartCountdown();
    }

    [ObservableProperty] private string buttonReadedContent;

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
            ButtonReadedContent = $"{Resources.Btn_Readed_Text} ({countdown}s)";

            if (countdown > 0) return;
            timer.Stop();
            ButtonReadedContent = Resources.Btn_Readed_Text;
            CanNextStep = true;
        };

        timer.Start();
        ButtonReadedContent = $"{Resources.Btn_Readed_Text} ({countdown}s)";
    }
}