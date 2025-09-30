using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.App.ViewModels;

public partial class BusinessTypeSelectViewModel : ViewModelBase
{
    private readonly IDialogService? _dialogService;
    private readonly FlowData? _FlowData;
    private readonly IOptionsMonitor<GeneralOption>? _option;

    public BusinessTypeSelectViewModel()
    {
    }

    public BusinessTypeSelectViewModel(
        IDialogService dialogService,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IOptionsMonitor<GeneralOption> option,
        IAudioService audioService) :
        base(navigationService, localizationService, audioService)
    {
        _dialogService = dialogService;
        _option = option;
        _FlowData = navigationService.StartNewFlow<FlowData>();
    }

    [RelayCommand]
    private void SelectBusinessType(BusinessType type)
    {
        _FlowData!.BusinessType = type;
        CanNextStep = true;
        this.NavigationService!.NavigateTo(this._option!.CurrentValue.DeviceType == IdentityDeviceType.IdCardReader
            ? typeof(AuthByScanIdCardViewModel)
            : typeof(AuthByScanPassportViewModel));
    }

    [RelayCommand]
    private async Task ChangeLanguage()
    {
        var result = await _dialogService!.ShowDialogAsync<LangChangedDialogModel>();
    }
}