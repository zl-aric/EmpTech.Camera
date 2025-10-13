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
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public INavigationService NavigationService { get; }
    private readonly IOptionsMonitor<WorkTimeOption> _workTimeOptions;
    private readonly DispatcherTimer _workTimeCheckTimer;

    public MainWindowViewModel(INavigationService navigationService,
        IDialogService dialogService,
        ILocalizationService localizationService,
        ILogger<MainWindowViewModel> logger,
        IOptionsMonitor<WorkTimeOption> workTimeOptions)
        : base(navigationService, localizationService, null, null, logger, dialogService)
    {
        NavigationService = navigationService;
        _workTimeOptions = workTimeOptions;

        // 初始化工作时间检查定时器
        _workTimeCheckTimer = new DispatcherTimer();
        _workTimeCheckTimer.Interval = TimeSpan.FromMinutes(1); // 每分钟检查一次
        _workTimeCheckTimer.Tick += OnWorkTimeCheckTimerTick!;
        _workTimeCheckTimer.Start();
        NavigationService.StartNewFlow();
        NavigationService.NavigateTo<BusinessTypeSelectViewModel>();
        CheckAndLockScreenIfNeeded();
    }

    [RelayCommand]
    public async Task Out()
    {
        SyncActivityContext();
        this.Logger?.LogInformation("正在退出系统");
        var result = await this.DialogService?.ShowDialogAsync<AdminConfirmDialogModel>();
        this.Logger?.LogInformation($"密码验证结果:{result}", result.ToString());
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
        SyncActivityContext();
        this.Logger?.LogInformation("正在打开配置页面");
        var result = await this.DialogService?.ShowDialogAsync<AdminConfirmDialogModel>();
        this.Logger?.LogInformation($"密码验证结果:{result}", result.ToString());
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
        if (!_workTimeOptions.CurrentValue.IsInWorkTime() &&
            _workTimeOptions.CurrentValue.Enable &&
            NavigationService.CurrentViewModel?.GetType() == typeof(BusinessTypeSelectViewModel))
        {
            NavigationService.NavigateTo<LockScreenViewModel>();
        }
    }
}