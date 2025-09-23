using System;
using EmpTech.Camera.App.ViewModels;

namespace EmpTech.Camera.App.Navigation;

// INavigationService.cs
public interface INavigationService
{
    ViewModelBase? CurrentViewModel { get; }

    T StartNewFlow<T>();

    void NavigateTo(Type viewModelType, bool cacheEnable = true);

    void NavigateTo<T>(bool cacheEnable = true) where T : ViewModelBase;

    bool CanGoBack();
    void GoBack();
}