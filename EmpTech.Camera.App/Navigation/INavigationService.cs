using System;
using EmpTech.Camera.App.ViewModels;

namespace EmpTech.Camera.App.Navigation;

// INavigationService.cs
public interface INavigationService
{
    ViewModelBase? CurrentViewModel { get; }

    void StartNewFlow();
    
    void NavigateTo(Type viewModelType);

    void NavigateTo<T>() where T : ViewModelBase;

    bool CanGoBack();
    void GoBack();
}