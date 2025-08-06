using System;
using Avalonia.Controls;
using EmpTech.Camera.App.Navigation;

namespace EmpTech.Camera.App.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public INavigationService NavigationService { get; }
    
    public MainWindowViewModel(INavigationService navigationService)
    {
        NavigationService = navigationService;
        NavigationService.NavigateTo<AuthenticationViewModel>();
    }
}