using EmpTech.Camera.App.Navigation;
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
}