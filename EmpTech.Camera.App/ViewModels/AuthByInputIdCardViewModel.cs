using System.ComponentModel.Design.Serialization;
using EmpTech.Camera.App.Navigation;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByInputIdCardViewModel : ViewModelBase
{
    public AuthByInputIdCardViewModel()
    {
        this.CanNextStep = false;
    }

    public AuthByInputIdCardViewModel(INavigationService navigationService) : base(navigationService)
    {
        this.CanNextStep = false;
    }
}