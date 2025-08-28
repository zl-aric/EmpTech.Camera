using System;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<string> LanguagesList { get; }

    public MainViewModel()
    {
        LanguagesList = ["中文", "English"];
        SelectedLanguage = "中文";
    }

    public MainViewModel(INavigationService navigationService) : base(navigationService)
    {
        LanguagesList = ["中文", "English"];
        SelectedLanguage = "中文";
    }

    [ObservableProperty] private string selectedLanguage;

    [RelayCommand]
    public void StartFlow()
    {
        this.NavigationService!.StartNewFlow<IdentitySelectViewModel>();
    }
}