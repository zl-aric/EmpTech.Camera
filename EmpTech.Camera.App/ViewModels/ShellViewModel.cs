using System;
using Avalonia.Controls;
using EmpTech.Camera.App.Navigation;

namespace EmpTech.Camera.App.ViewModels;

public class ShellViewModel : ViewModelBase
{
    public INavigationService NavigationService { get; }
    
    public ShellViewModel(INavigationService navigationService)
    {
        NavigationService = navigationService;
        NavigationService.NavigateTo<StartViewModel>();
    }
}