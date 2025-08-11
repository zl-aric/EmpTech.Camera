using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Navigation;

// NavigationService.cs
public partial class NavigationService : ObservableObject, INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Stack<ViewModelBase> _navigationStack = new();
    
    [ObservableProperty]
    private ViewModelBase? _currentViewModel;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo(Type viewModelType)
    {
        if (!typeof(ViewModelBase).IsAssignableFrom(viewModelType))
            throw new ArgumentException("无效的ViewModel类型");

        var method = GetType()
            .GetMethod(nameof(NavigateTo),types:[])!
            .MakeGenericMethod(viewModelType);
        
        method.Invoke(this, null);
    }

    public void NavigateTo<T>() where T : ViewModelBase => NavigateTo<T>(null);
   
    public void NavigateTo<T>(Action<T>? initAction) where T : ViewModelBase
    {
        var viewModel = _serviceProvider.GetRequiredService<T>();
        initAction?.Invoke(viewModel);
        
        if (CurrentViewModel != null)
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