using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Trace;
using EmpTech.Camera.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Navigation;

// NavigationService.cs
public partial class NavigationService(IServiceProvider serviceProvider, ITraceContext traceContext)
    : ObservableObject, INavigationService
{
    private readonly ITraceContext? _traceContext = traceContext;
    private readonly IServiceProvider? _rootProvider = serviceProvider;
    private IServiceScope? _currentFlowScope;
    private readonly Stack<ViewModelBase>? _navigationStack = new();

    [ObservableProperty] private ViewModelBase? _currentViewModel;

    // 启动新流程
    public T StartNewFlow<T>() where T : notnull
    {
        _traceContext!.EndFlow();
        _traceContext.StartNewFlow();
        
        _currentFlowScope?.Dispose(); // 清空上一次流程
        _currentFlowScope = _rootProvider!.CreateScope();
        var result = _currentFlowScope.ServiceProvider.GetRequiredService<T>();
        return result;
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
        var provider = _currentFlowScope?.ServiceProvider ?? _rootProvider;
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