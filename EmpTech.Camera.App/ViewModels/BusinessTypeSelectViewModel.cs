using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class BusinessTypeSelectViewModel : ViewModelBase
{
    private readonly IDialogService? _dialogService;
    private readonly FlowData? _FlowData;
    
    public BusinessTypeSelectViewModel()
    {
    }

    public BusinessTypeSelectViewModel(
        IDialogService dialogService,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService) :
        base(navigationService, localizationService, audioService)
    {
        _dialogService = dialogService;
        _FlowData = navigationService.StartNewFlow<FlowData>();
    }

    [RelayCommand]
    private void SelectBusinessType(BusinessType type)
    {
        _FlowData!.BusinessType = type;
        CanNextStep = true;
        this.NavigationService!.NavigateTo(typeof(AuthByScanIdCardViewModel));
    }

    [RelayCommand]
    private async Task ChangeLanguage()
    {
        var result = await _dialogService.ShowDialogAsync<LangChangedDialogModel>();
    }
}