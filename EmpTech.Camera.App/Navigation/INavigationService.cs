using System;
using EmpTech.Camera.App.ViewModels;

namespace EmpTech.Camera.App.Navigation;

// INavigationService.cs
public interface INavigationService
{
    ViewModelBase? CurrentViewModel { get; }

    void StartNewFlow<T>() where T : ViewModelBase;
    
    void NavigateTo(Type viewModelType);

    void NavigateTo<T>() where T : ViewModelBase;

    bool CanGoBack();
    void GoBack();
}