using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class IdentitySelectViewModel : ViewModelBase
{
    public IdentitySelectViewModel()
    {
    }

    public IdentitySelectViewModel(INavigationService navigationService, FlowData flowData) : base(navigationService,
        flowData)
    {
    }

    [RelayCommand]
    private void ChangedIdentity(IdentityType identity)
    {
        this.FlowData!.IdentityType = identity;
        this.NavigationService!.NavigateTo<AuthTypeViewModel>();
    }
}