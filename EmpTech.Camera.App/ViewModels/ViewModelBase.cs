using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Navigation;

namespace EmpTech.Camera.App.ViewModels;

public partial class ViewModelBase : ObservableObject
{
    protected readonly INavigationService? NavigationService;

    protected ViewModelBase()
    {
    }

    protected ViewModelBase(INavigationService navigationService)
    {
        this.NavigationService = navigationService;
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
        OnBeforeNextStep();
        this.NavigationService?.NavigateTo(viewModelType);
        OnAfterNextStep();
    }

    protected virtual void OnBeforeNextStep()
    {
    }

    protected virtual void OnAfterNextStep()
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