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

    protected override void OnBeforeNextStep()
    {
        _logger.LogInformation($"OnBeforeNextStep:{IdCardNo}");
    }

    protected override void OnAfterNextStep()
    {
        _logger.LogInformation($"OnAfterNextStep:{IdCardNo}");
    }

    protected override void OnAfterCancel()
    {
        _logger.LogInformation($"OnAfterCancel");
        IdCardNo = string.Empty;
    }

    protected override void OnBeforeCancel()
    {
        _logger.LogInformation($"OnBeforeCancel");
    }

    protected override void OnBeforePrevStep()
    {
        _logger.LogInformation($"OnBeforePrevStep");
    }

    protected override void OnAfterPrevStep()
    {
        _logger.LogInformation($"OnAfterPrevStep");
    }
}