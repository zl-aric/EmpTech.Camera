using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class BusinessTypeSelectViewModel : ViewModelBase
{
    public BusinessTypeSelectViewModel()
    {
    }

    public BusinessTypeSelectViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData) : 
        base(navigationService, localizationService, audioService, flowData)
    {
        navigationService.StartNewFlow();
    }

    [RelayCommand]
    private void SelectBusinessType(BusinessType type)
    {
        this.FlowData!.BusinessType = type;
        CanNextStep = true;
        this.NavigationService!.NavigateTo(typeof(AuthByScanIdCardViewModel));
    }
}