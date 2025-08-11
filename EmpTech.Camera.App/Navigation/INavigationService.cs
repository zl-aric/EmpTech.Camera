using System;
using EmpTech.Camera.App.ViewModels;

namespace EmpTech.Camera.App.Navigation;

// INavigationService.cs
public interface INavigationService
{
    ViewModelBase? CurrentViewModel { get; }

    void NavigateTo(Type viewModelType);

    void NavigateTo<T>() where T : ViewModelBase;

    void NavigateTo<T>(Action<T>? initAction) where T : ViewModelBase;
    bool CanGoBack();
    void GoBack();
}