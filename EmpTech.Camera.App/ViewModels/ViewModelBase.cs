using System;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class ViewModelBase : ObservableObject
{
    public bool CacheEnable { get; set; } = false;

    protected IAudioService? AudioService { get; private set; }

    protected INavigationService? NavigationService { get; private set; }
    protected ILocalizationService? LocalizationService { get; private set; }
    protected FlowData? FlowData { get; private set; }

    protected ViewModelBase()
    {
    }

    protected ViewModelBase(INavigationService navigationService)
    {
        NavigationService = navigationService;
    }

    protected ViewModelBase(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService)
    {
        NavigationService = navigationService;
        LocalizationService = localizationService;
        AudioService = audioService;

        if (LocalizationService != null)
        {
            LocalizationService.LanguageChanged += OnLocalizationChanged;
        }
    }

    protected ViewModelBase(INavigationService navigationService, FlowData flowData)
    {
        NavigationService = navigationService;
        FlowData = flowData;
        if (FlowData != null)
        {
            SubHeaderPrefixText = FlowData.NameDescription;
            SubHeaderTip = FlowData.NoDescription;
        }
    }

    protected ViewModelBase(INavigationService navigationService, ILocalizationService localizationService)
    {
        NavigationService = navigationService;
        LocalizationService = localizationService;

        if (LocalizationService != null)
        {
            LocalizationService.LanguageChanged += OnLocalizationChanged;
        }
    }

    protected ViewModelBase(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData)
    {
        NavigationService = navigationService;
        LocalizationService = localizationService;
        AudioService = audioService;
        FlowData = flowData;
        if (FlowData != null)
        {
            SubHeaderPrefixText = FlowData.NameDescription;
            SubHeaderTip = FlowData.NoDescription;
        }
        if (LocalizationService != null)
        {
            LocalizationService.LanguageChanged += OnLocalizationChanged;
        }
    }

    [ObservableProperty] private bool showSpecicalButtons = true;
    [ObservableProperty] private string subHeaderPrefixText = string.Empty;
    [ObservableProperty] private string subHeaderTip = string.Empty;
    
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(NextStepCommand))]
    private bool canNextStep = true;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(PrevStepCommand))]
    private bool canPrevStep = true;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    private bool canCancel = true;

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

    [RelayCommand(CanExecute = nameof(CanPrevStep))]
    public void PrevStep()
    {
        OnPrevStep();
        NavigationService?.GoBack();
    }

    protected virtual void OnPrevStep()
    {
    }


    [RelayCommand(CanExecute = nameof(CanNextStep))]
    public void NextStep(Type viewModelType)
    {
        OnNextStep(viewModelType);
        NavigationService?.NavigateTo(viewModelType);
    }

    protected virtual void OnNextStep(Type viewModelType)
    {
    }


    [RelayCommand(CanExecute = nameof(CanCancel))]
    public void Cancel()
    {
        OnCancel();
        NavigationService?.NavigateTo<BusinessTypeSelectViewModel>();
    }

    protected virtual void OnCancel()
    {
    }


    protected virtual void Dispose(bool disposing)
    {
        if (disposing && LocalizationService != null)
        {
            LocalizationService.LanguageChanged -= OnLocalizationChanged;
        }
    }
}