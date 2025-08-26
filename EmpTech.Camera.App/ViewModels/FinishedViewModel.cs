using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class FinishedViewModel : ViewModelBase
{
    public FinishedViewModel()
    {
    }

    public FinishedViewModel(INavigationService navigationService, FlowData flowData) : base(navigationService,
        flowData)
    {
        
    }
}