using System;
using System.Collections.Generic;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.Navigation;

// NavigationService.cs
public partial class NavigationService(IServiceProvider serviceProvider, ILogger<NavigationService> logger)
    : ObservableObject, INavigationService
{
    private static readonly ActivitySource ActivitySource = new("Camera.Navigation");
    private IServiceScope? _currentFlowScope;
    private readonly Stack<ViewModelBase> _navigationStack = new();

    [ObservableProperty] private ViewModelBase? _currentViewModel;

    // 启动新流程
    public Activity? StartNewFlow()
    {
        // 结束之前的流程 Activity
        var currentActivity = Activity.Current;
        if (currentActivity != null)
        {
            logger.LogInformation("流程结束");
            currentActivity?.Stop();
            Activity.Current = null;
        }

        ActivityContext parentContext = default;
        var rootActive = ActivitySource.StartActivity(
            $"Flow",
            ActivityKind.Internal,
            parentContext);
        logger.LogInformation("流程开始");
        _currentFlowScope?.Dispose(); // 清空上一次流程
        _currentFlowScope = serviceProvider!.CreateScope();
        return rootActive;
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
        var newPageType = typeof(T);

        var provider = _currentFlowScope?.ServiceProvider ?? serviceProvider;
        var viewModel = provider.GetRequiredService<T>();
        var prePageType = CurrentViewModel?.GetType();
        //启动页面不设置上下文
        if (newPageType != typeof(MainViewModel))
        {
            var parentContext = Activity.Current?.Context ?? default;
            var newActivity = ActivitySource.StartActivity(
                $"NavigateTo",
                ActivityKind.Internal,
                parentContext);
            viewModel.SetActivity(newActivity);
        }

        logger.LogInformation(prePageType is not null
            ? $"离开{prePageType.Name}页面,进入{newPageType.Name}页面"
            : $"进入{newPageType.Name}页面");

        if (CurrentViewModel is { CacheEnable: true })
        {
            _navigationStack.Push(CurrentViewModel);
        }

        CurrentViewModel = viewModel;
    }

    public bool CanGoBack() => _navigationStack.Count > 0;

    public void GoBack()
    {
        if (!CanGoBack()) return;

        var prePageType = _navigationStack.Pop().GetType();
        //重新开始一个流程
        if (prePageType == typeof(BusinessTypeSingleViewModel) ||
            prePageType == typeof(BusinessTypeSelectViewModel))
        {
            var newActivity = this.StartNewFlow();
            logger.LogInformation($"返回到{prePageType.Name}页面");
            var provider = _currentFlowScope?.ServiceProvider ?? serviceProvider;
            var viewModel = (ViewModelBase)provider.GetRequiredService(prePageType);
            CurrentViewModel = viewModel;
            viewModel.SetActivity(newActivity);
        }
        else
        {
            var parentContext = Activity.Current?.Context ?? default;
            var newActivity = ActivitySource.StartActivity(
                $"NavigateTo",
                ActivityKind.Internal,
                parentContext);

            logger.LogInformation($"返回到{prePageType.Name}页面");
            var provider = _currentFlowScope?.ServiceProvider ?? serviceProvider;
            var viewModel = (ViewModelBase)provider.GetRequiredService(prePageType);
            CurrentViewModel = viewModel;
            viewModel.SetActivity(newActivity);
        }
    }
    
    /// <summary>
    /// 刷新当前视图模型
    /// </summary>
    public void Refresh()
    {
        if (CurrentViewModel == null) return;

        var currentPageType = CurrentViewModel.GetType();
        var provider = _currentFlowScope?.ServiceProvider ?? serviceProvider;
        
        // 创建新的视图模型实例
        var newViewModel = (ViewModelBase)provider.GetRequiredService(currentPageType);
        
        // 保持相同的Activity上下文
        newViewModel.SetActivity(CurrentViewModel.LocalActivity);
        
        logger.LogInformation($"刷新{currentPageType.Name}页面");
        
        // 替换当前视图模型
        CurrentViewModel = newViewModel;
    }
}