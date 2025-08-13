using EmpTech.Camera.App.Navigation;

namespace EmpTech.Camera.App.ViewModels;

public partial class BusinessTypeSelectViewModel : ViewModelBase
{
    public BusinessTypeSelectViewModel()
    {
    }

    public BusinessTypeSelectViewModel(INavigationService navigationService) : base(navigationService)
    {
    }
}