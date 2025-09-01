﻿using System;
using Avalonia.Controls;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;

namespace EmpTech.Camera.App.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public INavigationService NavigationService { get; }
    
    public MainWindowViewModel(INavigationService navigationService, ILanguageService languageService) : base(navigationService, languageService)
    {
        NavigationService = navigationService;
        NavigationService.NavigateTo<MainViewModel>();
    }
}