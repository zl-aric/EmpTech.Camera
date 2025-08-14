using System.ComponentModel.Design.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Navigation;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByInputIdCardViewModel : ViewModelBase
{
    private readonly ILogger _logger;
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

    [ObservableProperty] private string idCardNo;

    public AuthByInputIdCardViewModel()
    {
        CanNextStep = false;
    }

    public AuthByInputIdCardViewModel(INavigationService navigationService, ILogger<AuthByInputIdCardViewModel> logger)
        : base(navigationService)
    {
        _logger = logger;
        CanNextStep = false;
    }
}