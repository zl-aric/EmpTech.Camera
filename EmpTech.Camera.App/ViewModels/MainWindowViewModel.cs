using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Timer;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Settings.General;
using Microsoft.Extensions.Options;
using EmpTech.Camera.App.Settings.WorkTime;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public INavigationService NavigationService { get; }
    private readonly IOptionsMonitor<WorkTimeOption> _workTimeOptions;
    private readonly DispatcherTimer _workTimeCheckTimer;
    private DispatcherTimer? _longPressedTimer;

    [ObservableProperty]
    private bool _isOverlayVisible;

    public MainWindowViewModel(INavigationService navigationService, IServiceProvider provider)
        : base(provider)
    {
        NavigationService = navigationService;
        _workTimeOptions = provider.GetRequiredService<IOptionsMonitor<WorkTimeOption>>();
        _workTimeCheckTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMinutes(1) // 每分钟检查一次
        };
        _workTimeCheckTimer.Tick += OnWorkTimeCheckTimerTick!;
        _workTimeCheckTimer.Start();

        // 弹框打开时显示遮罩层，关闭时隐藏
        WeakReferenceMessenger.Default.Register<PauseCountdownMessage>(this, (r, m) =>
        {
            IsOverlayVisible = true;
        });
        WeakReferenceMessenger.Default.Register<ResumeCountdownMessage>(this, (r, m) =>
        {
            IsOverlayVisible = false;
        });

        _ = NavigationService!.NavigateToAsync<MainViewModel>();
        _ = CheckAndLockScreenIfNeededAsync();
    }

    [RelayCommand]
    public void OutPressed()
    {
        SyncActivityContext();
        if (_longPressedTimer == null)
        {
            _longPressedTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _longPressedTimer.Tick += async (sender, args) =>
            {
                _longPressedTimer.Stop();
                this.Logger?.LogInformation("正在退出系统");
                var result = await this.DialogService?.ShowDialogAsync<SysOutDialogModel>();
                this.Logger?.LogInformation($"密码验证结果:{result}", result.ToString());
                if (result == DialogResult.Yes)
                {
                    if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                    {
                        desktop.Shutdown();
                    }
                }
            };
        }

        _longPressedTimer?.Stop();
        _longPressedTimer?.Start();
    }

    [RelayCommand]
    public void Released()
    {
        _longPressedTimer?.Stop();
        _longPressedTimer = null;
    }

    [RelayCommand]
    public void SettingPressed()
    {
        SyncActivityContext();
        if (_longPressedTimer == null)
        {
            _longPressedTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _longPressedTimer.Tick += async (sender, args) =>
            {
                _longPressedTimer.Stop();
                this.Logger?.LogInformation("正在打开配置页面");
                var result = await this.DialogService!.ShowDialogAsync<AdminConfirmDialogModel>();
                this.Logger?.LogInformation($"密码验证结果:{result}", result.ToString());
                if (result == DialogResult.Yes)
                {
                    await NavigationService.NavigateToAsync<Settings.SettingViewModel>();
                }
            };
        }

        _longPressedTimer?.Stop();
        _longPressedTimer?.Start();
    }

    // 工作时间检查定时器回调
    private async void OnWorkTimeCheckTimerTick(object? sender, EventArgs e)
    {
        await CheckAndLockScreenIfNeededAsync();
    }

    // 检查是否需要锁屏
    private async Task CheckAndLockScreenIfNeededAsync()
    {
        if (!_workTimeOptions.CurrentValue.IsInWorkTime() &&
            _workTimeOptions.CurrentValue.Enable &&
            (NavigationService.CurrentViewModel?.GetType() == typeof(BusinessTypeSelectViewModel) ||
             NavigationService.CurrentViewModel?.GetType() == typeof(BusinessTypeSingleViewModel)))
        {
            await NavigationService.NavigateToAsync<LockScreenViewModel>();
        }
    }
}