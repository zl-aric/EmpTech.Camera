using System.ComponentModel.Design.Serialization;
using EmpTech.Camera.App.Navigation;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByInputIdCardViewModel : ViewModelBase
{
    private bool? isNextStepAllowed;

    public bool? IsNextStepAllowed
    {
        get => isNextStepAllowed;
        set
        {
            if (SetProperty(ref isNextStepAllowed, value))
            {
                CanNextStep = value ?? false;
            }
        }
    }
    
    public AuthByInputIdCardViewModel()
    {
    }

    public AuthByInputIdCardViewModel(INavigationService navigationService) : base(navigationService)
    {
    }
}