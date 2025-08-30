﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿using System;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Services.Localization;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class ViewModelBase : ObservableObject
{
    protected INavigationService? NavigationService { get; private set; }
    protected ILanguageService? LanguageService { get; private set; }
    protected FlowData? FlowData { get; private set; }

    protected ViewModelBase()
    {
    }

    protected ViewModelBase(INavigationService navigationService)
    {
        NavigationService = navigationService;
    }
    
    protected ViewModelBase(INavigationService navigationService, ILanguageService languageService)
    {
        NavigationService = navigationService;
        LanguageService = languageService;
        
        if (LanguageService != null)
        {
            LanguageService.LanguageChanged += OnLanguageChanged;
        }
    }
    
    protected ViewModelBase(INavigationService navigationService, FlowData flowData)
    {
        NavigationService = navigationService;
        FlowData = flowData;
    }
    
    protected ViewModelBase(INavigationService navigationService, ILanguageService languageService, FlowData flowData)
    {
        NavigationService = navigationService;
        LanguageService = languageService;
        FlowData = flowData;
        
        if (LanguageService != null)
        {
            LanguageService.LanguageChanged += OnLanguageChanged;
        }
    }

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(NextStepCommand))]
    private bool canNextStep = true;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(PrevStepCommand))]
    private bool canPrevStep = true;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    private bool canCancel = true;

    protected string GetLocalizedString(string key)
    {
        return LanguageService?.GetString(key) ?? key;
    }

    protected string GetLocalizedString(string key, params object[] args)
    {
        return LanguageService?.GetString(key, args) ?? key;
    }

    protected virtual void OnLanguageChanged(object sender, CultureInfo culture)
    {
        // 子类可重写此方法来处理特定属性的语言变更
    }

    public virtual void OnActivated()
    {
        // 子类可重写此方法来处理视图激活时的逻辑
    }

    [RelayCommand(CanExecute = nameof(CanPrevStep))]
    public void PrevStep()
    {
        OnBeforePrevStep();
        NavigationService?.GoBack();
        OnAfterPrevStep();
    }

    protected virtual void OnBeforePrevStep()
    {
    }

    protected virtual void OnAfterPrevStep()
    {
    }


    [RelayCommand(CanExecute = nameof(CanNextStep))]
    public void NextStep(Type viewModelType)
    {
        OnBeforeNextStep(viewModelType);
        NavigationService?.NavigateTo(viewModelType);
        OnAfterNextStep(viewModelType);
    }

    protected virtual void OnBeforeNextStep(Type viewModelType)
    {
    }

    protected virtual void OnAfterNextStep(Type viewModelType)
    {
    }

    [RelayCommand(CanExecute = nameof(CanCancel))]
    public void Cancel()
    {
        OnBeforeCancel();
        NavigationService?.NavigateTo<MainViewModel>();
        OnAfterCancel();
    }

    protected virtual void OnBeforeCancel()
    {
    }

    protected virtual void OnAfterCancel()
    {
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing && LanguageService != null)
        {
            LanguageService.LanguageChanged -= OnLanguageChanged;
        }
    }
}