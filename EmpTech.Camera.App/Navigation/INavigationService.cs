using System;
using EmpTech.Camera.App.ViewModels;

namespace EmpTech.Camera.App.Navigation;

// INavigationService.cs
public interface INavigationService
{
    ViewModelBase? CurrentViewModel { get; }

    T StartNewFlow<T>() where T : notnull;

    void NavigateTo(Type viewModelType);

    void NavigateTo<T>() where T : ViewModelBase;

    bool CanGoBack();
    void GoBack();
}