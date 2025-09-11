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

    public BusinessTypeSelectViewModel()
    {
    }

    public BusinessTypeSelectViewModel(
        IDialogService dialogService,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData) :
        base(navigationService, localizationService, audioService, flowData)
    {
        _dialogService = dialogService;
        navigationService.StartNewFlow();
    }

    [RelayCommand]
    private void SelectBusinessType(BusinessType type)
    {
        this.FlowData!.BusinessType = type;
        CanNextStep = true;
        this.NavigationService!.NavigateTo(typeof(AuthByScanIdCardViewModel));
    }

    [RelayCommand]
    private async Task ChangeLanguage()
    {
        var result = await _dialogService.ShowDialogAsync<LangChangedDialogModel>();
    }
}