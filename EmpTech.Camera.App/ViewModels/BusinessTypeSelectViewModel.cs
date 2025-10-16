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
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.App.ViewModels;

public partial class BusinessTypeSelectViewModel : ViewModelBase
{
    private readonly IOptionsMonitor<GeneralOption>? _option;

    public BusinessTypeSelectViewModel()
    {
    }

    public BusinessTypeSelectViewModel(
        IDialogService dialogService,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IOptionsMonitor<GeneralOption> option,
        ILogger<BusinessTypeSelectViewModel> logger,
        FlowData flowData,
        IAudioService audioService) :
        base(navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        _option = option;
    }
    
    [RelayCommand]
    private void SelectBusinessType(BusinessType type)
    {
        SyncActivityContext();
        this.Logger?.LogInformation("用户选择: {S}", type.ToString());
        this.FlowData!.BusinessType = type;
        CanNextStep = true;
        this.NavigationService!.NavigateTo(this._option!.CurrentValue.DeviceType == IdentityDeviceType.IdCardReader
            ? typeof(AuthByScanIdCardViewModel)
            : typeof(AuthByScanPassportViewModel));
    }

    [RelayCommand]
    private async Task ChangeLanguage()
    {
        SyncActivityContext();
        var result = await this.DialogService!.ShowDialogAsync<LangChangedDialogModel>();
        this.Logger?.LogInformation("系统语言切换到: {S}", this.LocalizationService?.CurrentCulture.Name);
    }
}