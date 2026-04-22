using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Settings.BType;
using EmpTech.Camera.App.Settings.DisWebSocket;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;

namespace EmpTech.Camera.App.ViewModels;

public partial class ViewModelBase : ObservableObject
{
    private int _isClosed = 0;
    public Activity? LocalActivity;

    /// <summary>
    /// 是否可以被导航记录
    /// </summary>
    public bool CacheEnable { get; set; } = true;

    /// <summary>
    /// 是否需要被统计
    /// </summary>
    public bool NeedRecorded { get; set; } = true;

    /// <summary>
    /// 页面ID
    /// </summary>
    protected long PageId { get; private set; }

    protected IServiceProvider? ServiceProvider { get; private set; }

    #region 配置项

    protected IOptionsMonitor<GeneralOption>? GeneralOption { get; private set; }
    protected IOptionsMonitor<BTypeOption>? BTypeOption { get; private set; }
    protected IOptionsMonitor<DisWebSocketExtenOption>? DisWebSocketExtenOption { get; private set; }

    #endregion

    #region 业务服务

    protected ILogger? Logger { get; private set; }
    protected IAudioService? AudioService { get; private set; }
    protected IDialogService? DialogService { get; private set; }
    protected INavigationService? NavigationService { get; private set; }
    protected ILocalizationService? LocalizationService { get; private set; }
    protected FlowData? FlowData { get; set; }

    protected BusinessFlowService? BusinessFlowService { get; private set; }

    protected TakePhotoRecordService? TakePhotoRecordService { get; private set; }

    #endregion

    /// <summary>
    /// 页面真正关闭前执行（资源释放、停止任务、关闭摄像头等）
    /// </summary>
    /// <returns></returns>
    protected virtual Task OnPageClosingAsync() => Task.CompletedTask;

    internal async Task InvokeClosingAsync()
    {
        if (Interlocked.Exchange(ref _isClosed, 1) == 1) return;
        await OnPageClosingAsync();
        if (PageId != 0) await BusinessFlowService!.UpdatePageLeaveAsync(PageId);
        Logger?.LogInformation("页面 {Name} 关闭", GetType().Name);

        LocalActivity?.Stop();
        LocalActivity?.Dispose();
        LocalActivity = null;
    }

    internal void ResetLifecycle()
    {
        _isClosed = 0;
    }

    public void SetActivity(Activity? activity)
    {
        this.LocalActivity = activity;
    }

    protected ViewModelBase(IServiceProvider? provider = null)
    {
        if (provider != null)
        {
            ServiceProvider = provider;

            #region 配置

            GeneralOption = provider.GetRequiredService<IOptionsMonitor<GeneralOption>>();

            BTypeOption = provider.GetRequiredService<IOptionsMonitor<BTypeOption>>();

            DisWebSocketExtenOption = provider.GetRequiredService<IOptionsMonitor<DisWebSocketExtenOption>>();

            #endregion

            #region 业务服务

            NavigationService = provider.GetRequiredService<INavigationService>();
            LocalizationService = provider.GetRequiredService<ILocalizationService>();
            AudioService = provider.GetRequiredService<IAudioService>();
            DialogService = provider.GetRequiredService<IDialogService>();
            BusinessFlowService = provider.GetRequiredService<BusinessFlowService>();
            Logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(GetType());
            FlowData = provider.GetRequiredService<FlowData>();
            TakePhotoRecordService = provider.GetRequiredService<TakePhotoRecordService>();

            #endregion

            InitializeLocalization();
            InitializeFlowData();
        }

        var path = Path.Combine(AppContext.BaseDirectory, "VersionInfo.ini");
        SDKVersion = File.ReadAllText(path);
    }


    private void InitializeLocalization()
    {
        if (LocalizationService != null)
        {
            LocalizationService.LanguageChanged += OnLocalizationChanged;
        }
    }

    private void InitializeFlowData()
    {
        if (FlowData == null) return;
        SubHeaderPrefixText = FlowData.NameDescription;
        SubHeaderTip = FlowData.NoDescription;
    }

    [ObservableProperty] private bool showSpecicalButtons = true;
    [ObservableProperty] private string subHeaderPrefixText = string.Empty;
    [ObservableProperty] private string subHeaderTip = string.Empty;
    [ObservableProperty] private string sDKVersion = string.Empty;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(NextStepCommand))]
    private bool canNextStep = true;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(PrevStepCommand))]
    private bool canPrevStep = true;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AutoCancelCommand))]
    [NotifyCanExecuteChangedFor(nameof(ManualCancelCommand))]
    private bool canCancel = true;

    /// <summary>
    /// 同步线程上下文
    /// </summary>
    protected void SyncActivityContext()
    {
        if (this.LocalActivity != null && Activity.Current != this.LocalActivity)
            Activity.Current = this.LocalActivity;
    }

    protected string GetLocalizedString(string key)
    {
        return LocalizationService?.GetString(key) ?? key;
    }

    protected string GetLocalizedString(string key, params object[] args)
    {
        return LocalizationService?.GetString(key, args) ?? key;
    }

    protected virtual void OnLocalizationChanged(object sender, CultureInfo culture)
    {
        // 子类可重写此方法来处理特定属性的语言变更
    }

    protected virtual Task OnPrevStep()
    {
        return Task.CompletedTask;
    }

    [RelayCommand(CanExecute = nameof(CanPrevStep))]
    public async Task PrevStep()
    {
        SyncActivityContext();
        await OnPrevStep();
        NavigationService?.GoBackAsync();
    }

    public async Task GoHomeAsync()
    {
        var isSingle = false;
        if (this.GeneralOption == null) return;
        var businessType = this.BTypeOption?.CurrentValue.BusinessType ??
                           EmpTech.Camera.Data.Enums.BusinessType.ExitAndEntry;
        isSingle = BitOperations.PopCount((uint)businessType) == 1 ||
                   this.GeneralOption!.CurrentValue.CaptureMode == CaptureMode.Multi;
        if (isSingle)
            await NavigationService!.NavigateToAsync<BusinessTypeSingleViewModel>();
        else
            await NavigationService!.NavigateToAsync<BusinessTypeSelectViewModel>();
    }

    public bool JudgeIsSingleCapture()
    {
        var businessType = this.BTypeOption?.CurrentValue.BusinessType ??
                           EmpTech.Camera.Data.Enums.BusinessType.ExitAndEntry;
        return BitOperations.PopCount((uint)businessType) == 1 ||
               this.GeneralOption!.CurrentValue.CaptureMode == CaptureMode.Single;
    }

    protected virtual Task OnNextStep(Type viewModelType)
    {
        return Task.CompletedTask;
    }


    [RelayCommand(CanExecute = nameof(CanNextStep))]
    public async Task NextStep(Type viewModelType)
    {
        SyncActivityContext();
        await OnNextStep(viewModelType);
        await NavigationService!.NavigateToAsync(viewModelType);
    }

    protected virtual Task OnManualCancel()
    {
        return Task.CompletedTask;
    }

    [RelayCommand(CanExecute = (nameof(CanCancel)))]
    public async Task ManualCancel()
    {
        SyncActivityContext();
        await OnManualCancel();
        var tipText = GetLocalizedString("CancelBusiness.Tip");
        var yesText = GetLocalizedString("CancelBusiness.Yes");
        var noText = GetLocalizedString("CancelBusiness.No");
        var result = await DialogService!.ShowConfirmAsync(tipText,
            MessageDialogType.Warning,
            noText, yesText,
            MessageDialogButtonType.YesOrNo);
        if (result == DialogResult.No)
        {
            await BusinessFlowService!.CancelFlowAsync(this.FlowData!.FlowId!.Value, true);
            await GoHomeAsync();
            NavigationService!.CancelCurrentFlow(1);
        }
    }

    protected virtual Task OnAutoCancel()
    {
        return Task.CompletedTask;
    }

    [RelayCommand(CanExecute = nameof(CanCancel))]
    public async Task AutoCancel()
    {
        SyncActivityContext();
        await BusinessFlowService!.CancelFlowAsync(this.FlowData!.FlowId!.Value, false);
        await OnAutoCancel();
        await GoHomeAsync();
        NavigationService!.CancelCurrentFlow(2);
    }

    protected virtual Task OnLoaded()
    {
        return Task.CompletedTask;
    }

    [RelayCommand]
    public async Task Loaded()
    {
        SyncActivityContext();
        if (NeedRecorded && this.FlowData != null && this.FlowData!.FlowId.HasValue)
        {
            var pageName = this.GetType().Name;
            this.PageId = await BusinessFlowService!.RecordPageEnterAsync(this.FlowData!.FlowId.Value, pageName);
        }

        await OnLoaded();
    }

    protected virtual Task OnDetachedFromVisualTree()
    {
        return Task.CompletedTask;
    }

    [RelayCommand]
    public async Task DetachedFromVisualTree()
    {
        SyncActivityContext();
        await OnDetachedFromVisualTree();
        //保底操作
        await InvokeClosingAsync();
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing && LocalizationService != null)
        {
            LocalizationService.LanguageChanged -= OnLocalizationChanged;
        }
    }
}