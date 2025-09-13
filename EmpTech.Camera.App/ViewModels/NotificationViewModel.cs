using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Controls;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class NotificationViewModel : ViewModelBase
{
    [ObservableProperty] private TipViewModel tip;
    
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
        
        // 根据 FlowData 初始化 Tip
        Tip = new TipViewModel
        {
            Age = flowData.Age,
            Sex = flowData.Sex
        };
    }
    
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

        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };

        timer.Tick += (sender, e) =>
        {
            countdown--;
            var readText = GetLocalizedString("Button.Read");
            ButtonReadContent = $"{readText} ({countdown}s)";

            if (countdown > 0) return;
            timer.Stop();
            ButtonReadContent = readText;
            CanNextStep = true;
        };

        timer.Start();
        var initialText = GetLocalizedString("Button.Read");
        ButtonReadContent = $"{initialText} ({countdown}s)";
    }
}

public class TipViewModel
{
    public int Age { get; set; }
    public SexType Sex { get; set; }
}

public class TipDataTemplateSelector : IDataTemplate
{
    public Control? Build(object? param)
    {
        if (param is TipViewModel tip)
        {
            if (tip.Age < 10)
            {
                return new ChildTipControl { Width = 860 };
            }

            return tip.Sex == SexType.Man
                ? new ManTipControl { Width = 860 }
                : new WomenTipControl { Width = 860 };
        }

        return new ManTipControl { Width = 860 };
    }

    public bool Match(object? data) => data is TipViewModel;
}