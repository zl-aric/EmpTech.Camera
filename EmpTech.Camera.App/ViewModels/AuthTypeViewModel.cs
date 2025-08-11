using EmpTech.Camera.App.Navigation;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthTypeViewModel : ViewModelBase
{
    public AuthTypeViewModel()
    {
    }

    public AuthTypeViewModel(INavigationService navigationService) : base(navigationService)
    {
    }
}