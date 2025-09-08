﻿using System;
using Avalonia.Controls;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;

namespace EmpTech.Camera.App.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public INavigationService NavigationService { get; }
    
    public MainWindowViewModel(INavigationService navigationService, ILocalizationService localizationService) : base(navigationService, localizationService)
    {
        NavigationService = navigationService;
        NavigationService.NavigateTo<BusinessTypeSelectViewModel>();
    }
}