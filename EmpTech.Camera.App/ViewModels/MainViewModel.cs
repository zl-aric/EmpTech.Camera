using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using Avalonia.Media;
using EmpTech.Camera.App.Audio;
using ManagedBass;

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

    public MainViewModel(INavigationService navigationService,
        ILocalizationService localizationService)
        : base(navigationService, localizationService)
    {
        LanguagesList =
        [
            new LanguageItem("zh", "中文", "中文"),
            new LanguageItem("en", "English", "English")
        ];
        SelectedLanguage = LanguagesList.FirstOrDefault(l => l.Key == localizationService.CurrentCulture.Name) ??
                           LanguagesList[0];
    }


    [ObservableProperty] private LanguageItem selectedLanguage;

    partial void OnSelectedLanguageChanged(LanguageItem value)
    {
        LocalizationService?.ChangeLanguage(value.Key);
    }

    [RelayCommand]
    public void StartFlow()
    {
        this.NavigationService!.StartNewFlow<IdentitySelectViewModel>();
    }

    [RelayCommand]
    public void GoSetting()
    {
        this.NavigationService!.NavigateTo<LocalizationEditorViewModel>();
    }
}