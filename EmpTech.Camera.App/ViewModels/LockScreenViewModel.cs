using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using Microsoft.Extensions.Options;
using EmpTech.Camera.App.Settings.WorkTime;

namespace EmpTech.Camera.App.ViewModels;

public partial class LockScreenViewModel : ViewModelBase
{
    private readonly IOptionsMonitor<WorkTimeOption> _workTimeOptions;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private string _currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

    [ObservableProperty] private string _lockMessage = "系统已锁定";

    [ObservableProperty] private string _workTimeMessage = "";

    public LockScreenViewModel()
    {
        CacheEnable = false;
    }

    public LockScreenViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        ILocalizationService localizationService,
        IOptionsMonitor<WorkTimeOption> workTimeOptions)
        : base(navigationService, localizationService)
    {
        _dialogService = dialogService;
        CacheEnable = false;
        _workTimeOptions = workTimeOptions;
        UpdateWorkTimeMessage();

        // 启动定时器更新时间显示
        var timer = new System.Threading.Timer(_ => { CurrentTime = DateTime.Now.ToString("HH:mm:ss"); },
            null, TimeSpan.Zero, TimeSpan.FromSeconds(1));
    }

    private void UpdateWorkTimeMessage()
    {
        var workTimeOption = _workTimeOptions.CurrentValue;
        if (!workTimeOption.Enable)
        {
            WorkTimeMessage = "工作时间限制已禁用";
            return;
        }

        var now = DateTime.Now;
        var currentTime = now.TimeOfDay;

        foreach (var period in workTimeOption.Periods)
        {
            if (currentTime >= period.StartTime && currentTime <= period.EndTime)
            {
                WorkTimeMessage = $"工作时间: {period.StartTime:hh\\:mm} - {period.EndTime:hh\\:mm}";
                return;
            }
        }

        WorkTimeMessage = "当前为非工作时间";
    }

    [RelayCommand]
    private void Unlock()
    {
        // 简单的解锁逻辑，实际应用中可能需要密码验证
        NavigationService.NavigateTo<BusinessTypeSelectViewModel>();
    }

    [RelayCommand]
    private void CheckUnlock()
    {
        // 检查是否可以解锁（在工作时间内）
        if (IsInWorkTime())
        {
            Unlock();
        }
        else
        {
            UpdateWorkTimeMessage();
        }
    }

    private bool IsInWorkTime()
    {
        var workTimeOption = _workTimeOptions.CurrentValue;
        if (!workTimeOption.Enable)
            return true;

        var now = DateTime.Now;
        var currentTime = now.TimeOfDay;

        foreach (var period in workTimeOption.Periods)
        {
            if (currentTime >= period.StartTime && currentTime <= period.EndTime)
            {
                return true;
            }
        }

        return false;
    }
}