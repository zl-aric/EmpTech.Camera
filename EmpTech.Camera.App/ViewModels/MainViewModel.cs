using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Services.Localization;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<LanguageItem> LanguagesList { get; }

    public MainViewModel()
    {
        LanguagesList = new ObservableCollection<LanguageItem>
        {
            new("zh", "中文", "中文"),
            new("en", "English", "English")
        };
        SelectedLanguage = LanguagesList[0];
    }

    public MainViewModel(INavigationService navigationService, ILanguageService languageService) : base(navigationService, languageService)
    {
        LanguagesList = new ObservableCollection<LanguageItem>
        {
            new("zh", "中文", "中文"),
            new("en", "English", "English")
        };
        SelectedLanguage = LanguagesList.FirstOrDefault(l => l.Key == languageService.CurrentCulture.Name) ?? LanguagesList[0];
    }

    [ObservableProperty] private LanguageItem selectedLanguage;

    partial void OnSelectedLanguageChanged(LanguageItem value)
    {
        if (value != null && LanguageService != null)
        {
            LanguageService.ChangeLanguage(value.Key);
        }
    }

    [RelayCommand]
    public void StartFlow()
    {
        this.NavigationService!.StartNewFlow<IdentitySelectViewModel>();
    }
}