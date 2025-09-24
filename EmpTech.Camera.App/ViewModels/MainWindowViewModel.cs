using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public INavigationService NavigationService { get; }
    private readonly IDialogService _dialogService;

    public MainWindowViewModel(INavigationService navigationService,
        IDialogService dialogService,
        ILocalizationService localizationService) : base(navigationService, localizationService)
    {
        NavigationService = navigationService;
        _dialogService = dialogService;
        NavigationService.NavigateTo<BusinessTypeSelectViewModel>();
    }

    [RelayCommand]
    public async Task Out()
    {
        var result = await _dialogService.ShowDialogAsync<AdminConfirmDialogModel>();
        if (result == DialogResult.Ok)
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.Shutdown(); 
            }
        }
    }

    [RelayCommand]
    public async Task Setting()
    {
        var result = await _dialogService.ShowDialogAsync<AdminConfirmDialogModel>();
        if (result == DialogResult.Ok)
        {
           NavigationService.NavigateTo<Settings.SettingViewModel>(false);
        }
    }
}