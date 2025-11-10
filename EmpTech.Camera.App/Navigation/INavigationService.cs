using System;
using System.Diagnostics;
using EmpTech.Camera.App.ViewModels;

namespace EmpTech.Camera.App.Navigation;

// INavigationService.cs
public interface INavigationService
{
    ViewModelBase? CurrentViewModel { get; }

    Activity? StartNewFlow();

    void NavigateTo(Type viewModelType);

    void NavigateTo<T>() where T : ViewModelBase;

    bool CanGoBack();
    void GoBack();
    
    /// <summary>
    /// 刷新当前视图模型
    /// </summary>
    void Refresh();
}