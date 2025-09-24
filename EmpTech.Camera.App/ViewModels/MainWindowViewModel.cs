using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using System;
using Avalonia.Threading;
using Microsoft.Extensions.Options;
using EmpTech.Camera.App.Settings.WorkTime;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public INavigationService NavigationService { get; }
    private readonly IDialogService _dialogService;
    private readonly IOptionsMonitor<WorkTimeOption> _workTimeOptions;
    private readonly DispatcherTimer _workTimeCheckTimer;

    public MainWindowViewModel(INavigationService navigationService,
        IDialogService dialogService,
        ILocalizationService localizationService,
        IOptionsMonitor<WorkTimeOption> workTimeOptions) : base(navigationService, localizationService)
    {
        NavigationService = navigationService;
        _dialogService = dialogService;
        _workTimeOptions = workTimeOptions;
        
        // 初始化工作时间检查定时器
        _workTimeCheckTimer = new DispatcherTimer();
        _workTimeCheckTimer.Interval = TimeSpan.FromMinutes(1); // 每分钟检查一次
        _workTimeCheckTimer.Tick += OnWorkTimeCheckTimerTick!;
        _workTimeCheckTimer.Start();
        
        NavigationService.NavigateTo<BusinessTypeSelectViewModel>();
    }

    [RelayCommand]
    public async Task Out()
    {
        var result = await _dialogService.ShowDialogAsync<AdminConfirmDialogModel>();
        if (result == DialogResult.Ok)
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.Shutdown(); 
            }
        }
    }

    [RelayCommand]
    public async Task Setting()
    {
        var result = await _dialogService.ShowDialogAsync<AdminConfirmDialogModel>();
        if (result == DialogResult.Ok)
        {
           NavigationService.NavigateTo<Settings.SettingViewModel>();
        }
    }
    
    // 工作时间检查定时器回调
    private void OnWorkTimeCheckTimerTick(object? sender, EventArgs e)
    {
        CheckAndLockScreenIfNeeded();
    }
    
    // 检查是否需要锁屏
    private void CheckAndLockScreenIfNeeded()
    {
        var workTimeOption = _workTimeOptions.CurrentValue;
        
        // 如果工作时间检查未启用，则不锁屏
        if (!workTimeOption.Enable)
            return;
        
        // 检查当前时间是否在工作时间内
        if (!IsInWorkTime(workTimeOption))
        {
            // 如果当前不在锁屏页面，则导航到锁屏页面
            var currentViewModel = NavigationService.CurrentViewModel;
            if (currentViewModel?.GetType() != typeof(LockScreenViewModel))
            {
                NavigationService.NavigateTo<LockScreenViewModel>();
            }
        }
    }
    
    // 检查当前时间是否在工作时间内
    private bool IsInWorkTime(WorkTimeOption workTimeOption)
    {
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