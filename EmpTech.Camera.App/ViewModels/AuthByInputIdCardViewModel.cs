using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Layout;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByInputIdCardViewModel : ViewModelBase
{
    private readonly ILogger _logger;

    [ObservableProperty] private bool? isIdCardValid = null;

    [ObservableProperty] private string idCardNo = string.Empty;

    [ObservableProperty] private string subHeaderText = string.Empty;

    [ObservableProperty] private SubHeaderTextState subHeaderTextState = SubHeaderTextState.Default;

    public AuthByInputIdCardViewModel()
    {
        CanNextStep = false;
        SubHeaderText = "请输入18位数身份证号码";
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
        SubHeaderText = localizationService.GetString("AuthInput.SubTitle");
    }

    partial void OnIsIdCardValidChanged(bool? value)
    {
        if (value.HasValue)
        {
            if (value.Value == true)
            {
                SubHeaderTextState = SubHeaderTextState.Successful;
                SubHeaderText = this.LocalizationService!.GetString("AuthInput.SubSuccessfulTitle");
                CanNextStep = true;
            }
            else
            {
                SubHeaderTextState = SubHeaderTextState.Failed;
                SubHeaderText = this.LocalizationService!.GetString("AuthInput.SubFailedTitle");
                CanNextStep = false;
            }
        }
        else
        {
            SubHeaderText = this.LocalizationService!.GetString("AuthInput.SubTitle");
            SubHeaderTextState = SubHeaderTextState.Default;
            CanNextStep = false;
        }
    }

    protected override void OnNextStep(Type viewModelType)
    {
        this.FlowData!.AuthType = AuthType.AuthByInputIdCard;
        this.FlowData!.No = this.IdCardNo;
        var (age, isMan) = EmpTechUnity.Parse(this.IdCardNo);
        this.FlowData!.Age = age;
        this.FlowData.Sex = isMan ? SexType.Man : SexType.Women;
    }
}