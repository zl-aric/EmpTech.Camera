using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.LicenseVerification;
using EmpTech.Camera.App.Dialogs;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ILicenseValidator? _licenseValidator;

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

    public MainViewModel(
        INavigationService navigationService,
        ILocalizationService localizationService,
        ILicenseValidator licenseValidator,
        IDialogService dialogService,
        ILogger<MainViewModel> logger)
        : base(navigationService: navigationService, localizationService: localizationService, dialogService: dialogService, logger: logger)
    {
        this._licenseValidator = licenseValidator;
        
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
    public async Task StartFlow()
    {
        // 系统授权校验
        if (_licenseValidator != null)
        {
            var validateLicenseResult = _licenseValidator.ValidateLicenseFile();
            if (!validateLicenseResult)
            {
                var message = LocalizationService!.GetErrorString("ValidateLicenseFailed");
                await DialogService!.ShowErrorAsync(message);
                return;
            }
        }
        
        // 授权校验通过，启动新流程
        this.NavigationService!.StartNewFlow();
    }

    [RelayCommand]
    public void GoSetting()
    {
        this.NavigationService!.NavigateTo<LocalizationEditorViewModel>();
    }
}