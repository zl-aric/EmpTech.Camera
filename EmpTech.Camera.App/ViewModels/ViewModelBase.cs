using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.App.ViewModels;

public partial class ViewModelBase : ObservableObject
{
    protected Activity? LocalActivity;
    public bool CacheEnable { get; set; } = true;

    protected IOptionsMonitor<GeneralOption>? GeneralOption { get; private set; }
    protected IDialogService? DialogService { get; private set; }

    protected ILogger? Logger { get; private set; }

    protected IAudioService? AudioService { get; private set; }

    protected INavigationService? NavigationService { get; private set; }
    protected ILocalizationService? LocalizationService { get; private set; }
    protected FlowData? FlowData { get; private set; }

    public void SetActivity(Activity? activity)
    {
        this.LocalActivity = activity;
    }

    protected ViewModelBase(
        IOptionsMonitor<GeneralOption>? option = null,
        INavigationService? navigationService = null,
        ILocalizationService? localizationService = null,
        IAudioService? audioService = null,
        FlowData? flowData = null,
        ILogger? logger = null,
        IDialogService? dialogService = null)
    {
        NavigationService = navigationService;
        LocalizationService = localizationService;
        AudioService = audioService;
        FlowData = flowData;
        Logger = logger;
        DialogService = dialogService;
        GeneralOption = option;
        InitializeLocalization();
        InitializeFlowData();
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
        var preType = NavigationService?.GoBack();
        //重新开始一个流程
        if (preType == typeof(BusinessTypeSingleViewModel) || preType == typeof(BusinessTypeSelectViewModel))
            NavigationService?.StartNewFlow();
    }

    public void GoHome()
    {
        var isSingle = false;
        if (this.GeneralOption == null) return;
        var businessType = this.GeneralOption.CurrentValue.BusinessType;
        if (BitOperations.PopCount((uint)businessType) == 1)
            isSingle = true;
        NavigationService?.StartNewFlow();
        if (isSingle)
            NavigationService?.NavigateTo<BusinessTypeSingleViewModel>();
        else
            NavigationService?.NavigateTo<BusinessTypeSelectViewModel>();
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
        NavigationService?.NavigateTo(viewModelType);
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
            GoHome();
    }

    protected virtual Task OnAutoCancel()
    {
        return Task.CompletedTask;
    }

    [RelayCommand(CanExecute = nameof(CanCancel))]
    public async Task AutoCancel()
    {
        SyncActivityContext();
        await OnAutoCancel();
        GoHome();
    }

    protected virtual Task OnAttachedToVisualTree()
    {
        return Task.CompletedTask;
    }

    [RelayCommand]
    public async Task AttachedToVisualTree()
    {
        SyncActivityContext();
        await OnAttachedToVisualTree();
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
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing && LocalizationService != null)
        {
            LocalizationService.LanguageChanged -= OnLocalizationChanged;
        }
    }
}