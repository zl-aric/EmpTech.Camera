using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Trace;
using EmpTech.Camera.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.Navigation;

// NavigationService.cs
public partial class NavigationService(IServiceProvider serviceProvider, ILogger<NavigationService> logger)
    : ObservableObject, INavigationService
{
    private IServiceScope? _currentFlowScope;
    private readonly Stack<ViewModelBase>? _navigationStack = new();

    [ObservableProperty] private ViewModelBase? _currentViewModel;

    // 启动新流程
    public void StartNewFlow()
    {
        if (GlobalActivityContext.Current != null)
        {
            logger.LogInformation("流程结束");
        }

        GlobalActivityContext.StartRootActivity();
        logger.LogInformation("开始一个新的拍照流程");
        _currentFlowScope?.Dispose(); // 清空上一次流程
        _currentFlowScope = serviceProvider!.CreateScope();
    }

    public void NavigateTo(Type viewModelType)
    {
        if (!typeof(ViewModelBase).IsAssignableFrom(viewModelType))
            throw new ArgumentException("无效的ViewModel类型");

        var method = GetType()
            .GetMethod(nameof(NavigateTo), types: [])!
            .MakeGenericMethod(viewModelType);

        method.Invoke(this, null);
    }

    public void NavigateTo<T>() where T : ViewModelBase
    {
        var type = typeof(T);
        GlobalActivityContext.StartSubActivity();
        logger.LogInformation($"进去{type.Name}页面");
        var provider = _currentFlowScope?.ServiceProvider ?? serviceProvider;
        var viewModel = provider.GetRequiredService<T>();

        if (CurrentViewModel is { CacheEnable: true })
        {
            _navigationStack.Push(CurrentViewModel);
        }

        CurrentViewModel = viewModel;
    }

    public bool CanGoBack() => _navigationStack.Count > 0;

    public void GoBack()
    {
        if (CanGoBack())
        {
            CurrentViewModel = _navigationStack.Pop();
        }
    }
}