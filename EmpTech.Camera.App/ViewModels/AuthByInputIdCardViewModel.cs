using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.WorkFlow;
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

    [ObservableProperty] private string idCardNo = string.Empty;

    public AuthByInputIdCardViewModel()
    {
        CanNextStep = false;
    }

    public AuthByInputIdCardViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        ILogger<AuthByInputIdCardViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData)
    {
        _logger = logger;
        CanNextStep = false;
    }

    protected override void OnBeforeNextStep(Type viewModelType)
    {
        this.FlowData!.IdCardNo = this.IdCardNo;
    }
}