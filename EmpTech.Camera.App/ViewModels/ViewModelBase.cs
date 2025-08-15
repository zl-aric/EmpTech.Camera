using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class ViewModelBase : ObservableObject
{
    protected INavigationService? NavigationService { get; private set; }
    protected FlowData? FlowData { get; private set; }

    protected ViewModelBase()
    {
    }

    protected ViewModelBase(INavigationService navigationService)
    {
        this.NavigationService = navigationService;
    }
    
    protected ViewModelBase(INavigationService navigationService, FlowData flowData)
    {
        this.NavigationService = navigationService;
        this.FlowData = flowData;
    }

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(NextStepCommand))]
    private bool canNextStep = true;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(PrevStepCommand))]
    private bool canPrevStep = true;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    private bool canCancel = true;

    [RelayCommand(CanExecute = nameof(CanPrevStep))]
    public void PrevStep()
    {
        OnBeforePrevStep();
        this.NavigationService?.GoBack();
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
        this.NavigationService?.NavigateTo(viewModelType);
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
        this.NavigationService?.NavigateTo<MainViewModel>();
        OnAfterCancel();
    }

    protected virtual void OnBeforeCancel()
    {
    }

    protected virtual void OnAfterCancel()
    {
    }
}