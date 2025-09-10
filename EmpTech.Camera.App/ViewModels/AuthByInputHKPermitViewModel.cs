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

public partial class AuthByInputHKPermitViewModel : ViewModelBase
{
    private readonly ILogger _logger;

    [ObservableProperty] private bool? isValid = null;

    [ObservableProperty] private string no = string.Empty;

    [ObservableProperty] private string subHeaderText = string.Empty;

    [ObservableProperty] private SubHeaderTextState subHeaderTextState = SubHeaderTextState.Default;

    public AuthByInputHKPermitViewModel()
    {
        CanNextStep = false;
        SubHeaderText = "请输入回乡证号码";
    }

    public AuthByInputHKPermitViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        ILogger<AuthByInputIdCardViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData)
    {
        _logger = logger;
        CanNextStep = false;
        SubHeaderText = localizationService.GetString("AuthInput.HKPermitSubTitle");
    }

    partial void OnIsValidChanged(bool? value)
    {
        if (value.HasValue)
        {
            if (value.Value == true)
            {
                SubHeaderTextState = SubHeaderTextState.Successful;
                SubHeaderText = this.LocalizationService!.GetString("AuthInput.HKPermitSuccessfulSubTitle");
                CanNextStep = true;
            }
            else
            {
                SubHeaderTextState = SubHeaderTextState.Failed;
                SubHeaderText = this.LocalizationService!.GetString("AuthInput.HKPermitFailedSubTitle");
                CanNextStep = false;
            }
        }
        else
        {
            SubHeaderText = this.LocalizationService!.GetString("AuthInput.HKPermitSubTitle");
            SubHeaderTextState = SubHeaderTextState.Default;
            CanNextStep = false;
        }
    }

    protected override void OnBeforeNextStep(Type viewModelType)
    {
        this.FlowData!.AuthType = AuthType.AuthByInputHKPermit;
        this.FlowData!.IdCardNo = this.No;
    }
}