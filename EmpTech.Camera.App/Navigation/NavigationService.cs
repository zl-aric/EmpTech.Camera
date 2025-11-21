using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.ViewModels;
using EmpTech.Camera.Service.WorkFlow;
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

    /// <summary>
    /// 关闭页面
    /// </summary>
    private async Task CloseCurrentPageAsync()
    {
        if (CurrentViewModel is null)
            return;
        await CurrentViewModel.InvokeClosingAsync();
    }

    /// <summary>
    /// 开一个新流程
    /// </summary>
    /// <returns></returns>
    public (Activity, FlowData) StartNewFlow([CallerMemberName] string name = "")
    {
        // 清理上一个 Flow scope
        _currentFlowScope?.Dispose();
        _currentFlowScope = serviceProvider.CreateScope();
        // 新建 Trace（无父节点）
        var newFlow = ActivitySource.StartActivity(name)!;
        logger.LogInformation("新的流程开始 TraceId={TraceId}", newFlow.TraceId);
        var flowData = _currentFlowScope.ServiceProvider.GetRequiredService<FlowData>();
        return (newFlow, flowData);
    }

    public void CancelCurrentFlow(int type)
    {
        this._currentFlowScope = null;
        this._navigationStack.Clear();
        var typeDesc = type switch
        {
            0 => "用户返回",
            1 => "用户取消",
            2 => "超时取消",
            _ => "未知情况"
        };
        logger.LogInformation("流程取消:{typeDesc}", typeDesc);
    }

    public void FinishCurrentFlow()
    {
        this._currentFlowScope = null;
        this._navigationStack.Clear();
        logger.LogInformation("流程结束");
    }

    public async Task NavigateToAsync(Type viewModelType)
    {
        if (!typeof(ViewModelBase).IsAssignableFrom(viewModelType))
            throw new ArgumentException("无效的ViewModel类型");

        var method = typeof(NavigationService)
            .GetMethod(nameof(NavigateToAsync), Type.EmptyTypes)!
            .MakeGenericMethod(viewModelType);

        var task = (Task)method.Invoke(this, null)!;
        await task;
    }

    public async Task NavigateToAsync<T>() where T : ViewModelBase
    {
        var oldContext = CurrentViewModel?.LocalActivity?.Context ?? Activity.Current?.Context ?? default;
        await CloseCurrentPageAsync();

        var newPageType = typeof(T);
        var provider = _currentFlowScope?.ServiceProvider ?? serviceProvider;
        var viewModel = provider.GetRequiredService<T>();

        //启动页面不设置上下文
        if (newPageType != typeof(MainViewModel))
        {
            var newActivity = ActivitySource.StartActivity(
                $"NavigateTo",
                ActivityKind.Internal,
                oldContext);
            viewModel.SetActivity(newActivity);
        }

        if (CurrentViewModel is { CacheEnable: true })
        {
            _navigationStack.Push(CurrentViewModel);
        }

        logger.LogInformation("进入{Name}页面", newPageType.Name);
        CurrentViewModel = viewModel;
    }

    public bool CanGoBack() => _navigationStack.Count > 0;

    public async Task GoBackAsync()
    {
        if (!CanGoBack()) return;

        var oldContext = CurrentViewModel?.LocalActivity?.Context ?? Activity.Current?.Context ?? default;
        await CloseCurrentPageAsync();

        var prePageType = _navigationStack.Pop().GetType();
        var provider = _currentFlowScope?.ServiceProvider ?? serviceProvider;
        var vm = (ViewModelBase)provider.GetRequiredService(prePageType);
        vm.ResetLifecycle();

        if (prePageType != typeof(BusinessTypeSingleViewModel) &&
            prePageType != typeof(BusinessTypeSelectViewModel))

        {
            var newActivity = ActivitySource.StartActivity(
                $"NavigateTo",
                ActivityKind.Internal,
                oldContext);
            vm.SetActivity(newActivity);
        }
        else
        {
            CancelCurrentFlow(0);
        }

        logger.LogInformation("返回{Name}页面", prePageType.Name);
        CurrentViewModel = vm;
    }

    /// <summary>
    /// 刷新当前视图模型
    /// </summary>
    public async Task RefreshAsync()
    {
        if (CurrentViewModel == null) return;

        var oldContext = CurrentViewModel.LocalActivity?.Context ?? Activity.Current?.Context ?? default;
        await CloseCurrentPageAsync();

        var currentPageType = CurrentViewModel.GetType();
        var provider = _currentFlowScope?.ServiceProvider ?? serviceProvider;

        // 创建新的视图模型实例
        var newViewModel = (ViewModelBase)provider.GetRequiredService(currentPageType);
        newViewModel.ResetLifecycle();
        newViewModel.SetActivity(ActivitySource.StartActivity("Refresh", ActivityKind.Internal, oldContext));

        // 替换当前视图模型
        CurrentViewModel = newViewModel;
        logger.LogInformation($"刷新{currentPageType.Name}页面");
    }
}