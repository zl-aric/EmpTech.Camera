using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EmpTech.Camera.App.ViewModels;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.Navigation;

// INavigationService.cs
public interface INavigationService
{
    ViewModelBase? CurrentViewModel { get; }

    (Activity, FlowData) StartNewFlow([CallerMemberName] string name = "");

    void CancelCurrentFlow(int type);
    
    void FinishCurrentFlow();
    
    Task NavigateToAsync(Type viewModelType);

    Task NavigateToAsync<T>() where T : ViewModelBase;

    bool CanGoBack();
    Task GoBackAsync();

    /// <summary>
    /// 刷新当前视图模型
    /// </summary>
    Task RefreshAsync();
}