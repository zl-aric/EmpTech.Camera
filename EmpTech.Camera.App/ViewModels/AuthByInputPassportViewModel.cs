using System;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByInputPassportViewModel : ViewModelBase
{
    private readonly ILogger? _logger;

    [ObservableProperty] private bool? isValid = null;

    [ObservableProperty] private string no = string.Empty;

    public AuthByInputPassportViewModel()
    {
        CanNextStep = false;
    }

    public AuthByInputPassportViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        ILogger<AuthByInputIdCardViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData)
    {
        _logger = logger;
        CanNextStep = false;
        ;
    }

    partial void OnIsValidChanged(bool? value)
    {
        if (value.HasValue)
        {
            CanNextStep = value.Value == true;
        }
        else
        {
            CanNextStep = false;
        }
    }

    protected override void OnBeforeNextStep(Type viewModelType)
    {
        this.FlowData!.AuthType = AuthType.AuthByInputPassport;
        this.FlowData!.IdCardNo = this.No;
    }
}