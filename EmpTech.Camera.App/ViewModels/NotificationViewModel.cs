﻿using System;
using System.Globalization;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Services.Localization;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class NotificationViewModel : ViewModelBase
{
    public NotificationViewModel()
    {
        StartCountdown();
    }

    public NotificationViewModel(INavigationService navigationService, ILanguageService languageService, FlowData flowData) : base(navigationService, languageService, flowData)
    {
        StartCountdown();
    }

    [ObservableProperty] private string buttonReadedContent = string.Empty;

    protected override void OnLanguageChanged(object sender, CultureInfo culture)
    {
        base.OnLanguageChanged(sender, culture);
        // 更新按钮文本
        if (CanNextStep)
        {
            ButtonReadedContent = GetLocalizedString("Btn_Readed_Text");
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
            var readedText = GetLocalizedString("Btn_Readed_Text");
            ButtonReadedContent = $"{readedText} ({countdown}s)";

            if (countdown > 0) return;
            timer.Stop();
            ButtonReadedContent = readedText;
            CanNextStep = true;
        };

        timer.Start();
        var initialText = GetLocalizedString("Btn_Readed_Text");
        ButtonReadedContent = $"{initialText} ({countdown}s)";
    }
}