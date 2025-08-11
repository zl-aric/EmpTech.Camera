using System;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Navigation;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public MainViewModel()
    {
    }

    public MainViewModel(INavigationService navigationService) : base(navigationService)
    {
    }
}