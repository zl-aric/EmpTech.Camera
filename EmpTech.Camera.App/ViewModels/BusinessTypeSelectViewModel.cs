using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class BusinessTypeSelectViewModel : ViewModelBase
{
    public BusinessTypeSelectViewModel()
    {
    }

    public BusinessTypeSelectViewModel(INavigationService navigationService, FlowData flowData) : base(
        navigationService, flowData)
    {
    }

    [RelayCommand]
    private void GoToNotification(BusinessType type)
    {
        this.FlowData!.BusinessType = type;
        CanNextStep = true;
        this.NavigationService!.NavigateTo(typeof(NotificationViewModel));
    }
}