using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using Microsoft.Extensions.Options;
using EmpTech.Camera.App.Settings.WorkTime;
using Avalonia.Threading;
using EmpTech.Camera.App.Dialogs.ViewModels;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class LockScreenViewModel : ViewModelBase
{
    private readonly IOptionsMonitor<WorkTimeOption> _workTimeOptions;
    private readonly DispatcherTimer _timeTimer;
    private readonly DispatcherTimer _checkUnlockTimer;
    private DispatcherTimer? _longPressTimer;

    [ObservableProperty] private string _currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

    [ObservableProperty] private string _lockMessage = "系统已锁定";

    [ObservableProperty] private string _workTimeMessage = "";

    public LockScreenViewModel()
    {
        CacheEnable = false;
        // 启动定时器更新时间显示
        _timeTimer = new DispatcherTimer();
        _timeTimer.Interval = TimeSpan.FromSeconds(1);
        _timeTimer.Tick += (sender, args) => { CurrentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); };
        _timeTimer.Start();

        // 启动定时检查解锁的定时器，每30秒检查一次
        _checkUnlockTimer = new DispatcherTimer();
        _checkUnlockTimer.Interval = TimeSpan.FromMinutes(1);
        _checkUnlockTimer.Tick += (sender, args) => { CheckUnlock(); };
        _checkUnlockTimer.Start();
    }

    public LockScreenViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        ILocalizationService localizationService,
        IOptionsMonitor<WorkTimeOption> workTimeOptions,
        ILogger<LockScreenViewModel> logger)
        : base(navigationService, localizationService, null, null, logger, dialogService)
    {
        CacheEnable = false;
        _workTimeOptions = workTimeOptions;
        UpdateWorkTimeMessage();

        // 启动定时器更新时间显示
        _timeTimer = new DispatcherTimer();
        _timeTimer.Interval = TimeSpan.FromSeconds(1);
        _timeTimer.Tick += (sender, args) => { CurrentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); };
        _timeTimer.Start();

        // 启动定时检查解锁的定时器，每30秒检查一次
        _checkUnlockTimer = new DispatcherTimer();
        _checkUnlockTimer.Interval = TimeSpan.FromSeconds(30);
        _checkUnlockTimer.Tick += (sender, args) => { CheckUnlock(); };
        _checkUnlockTimer.Start();
    }

    // 释放资源
    public void Dispose()
    {
        _timeTimer?.Stop();
        _checkUnlockTimer?.Stop();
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

    // 检查是否可以解锁（在工作时间内）
    private void CheckUnlock()
    {
        if (IsInWorkTime())
        {
            Unlock();
        }
        else
        {
            UpdateWorkTimeMessage();
        }
    }

    public void Unlock()
    {
        // 简单的解锁逻辑，实际应用中可能需要密码验证
        NavigationService.StartNewFlow();
        NavigationService.NavigateTo<BusinessTypeSelectViewModel>();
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

    [RelayCommand]
    public void Released()
    {
        _longPressTimer?.Stop();
    }

    [RelayCommand]
    public void Pressed()
    {
        SyncActivityContext();
        if (_longPressTimer == null)
        {
            _longPressTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(3)
            };
            _longPressTimer.Tick += OnLongPressTimerTick;
        }

        _longPressTimer?.Stop();
        _longPressTimer?.Start();
    }

    private async void OnLongPressTimerTick(object? sender, EventArgs e)
    {
        _longPressTimer?.Stop();
        var result = await this.DialogService.ShowDialogAsync<AdminConfirmDialogModel>();
        if (result == DialogResult.Ok)
        {
            NavigationService.StartNewFlow();
            NavigationService.NavigateTo<BusinessTypeSelectViewModel>();
        }
    }
}