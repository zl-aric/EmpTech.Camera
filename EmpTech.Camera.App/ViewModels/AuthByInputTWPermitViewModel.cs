using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByInputTWPermitViewModel : ViewModelBase
{
    private readonly ILogger? _logger;
    private readonly TakePhotoRecordService? _photoRecordService;
    private readonly IOptionsMonitor<TakePhotoOption>? _takePhotoOption;
    private readonly IDialogService? _dialogService;

    [ObservableProperty] private bool? isValid = null;

    [ObservableProperty] private string no = string.Empty;

    [ObservableProperty] private string subHeaderText = string.Empty;

    [ObservableProperty] private SubHeaderTextState subHeaderTextState = SubHeaderTextState.Default;

    public AuthByInputTWPermitViewModel()
    {
        CanNextStep = false;
        SubHeaderText = "请输入台胞证号码";
    }

    public AuthByInputTWPermitViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        IOptionsMonitor<TakePhotoOption> takePhotoOption,
        TakePhotoRecordService takePhotoRecordService,
        IDialogService dialogService,
        ILogger<AuthByInputIdCardViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData)
    {
        _logger = logger;
        _takePhotoOption = takePhotoOption;
        _dialogService = dialogService;
        _photoRecordService = takePhotoRecordService;
        CanNextStep = false;
        SubHeaderText = localizationService.GetString("AuthInput.TWPermitSubTitle");
    }

    partial void OnIsValidChanged(bool? value)
    {
        if (value.HasValue)
        {
            if (value.Value == true)
            {
                SubHeaderTextState = SubHeaderTextState.Successful;
                SubHeaderText = this.LocalizationService!.GetString("AuthInput.TWPermitSuccessfulSubTitle");
                CanNextStep = true;
            }
            else
            {
                SubHeaderTextState = SubHeaderTextState.Failed;
                SubHeaderText = this.LocalizationService!.GetString("AuthInput.TWPermitFailedSubTitle");
                CanNextStep = false;
            }
        }
        else
        {
            SubHeaderText = this.LocalizationService!.GetString("AuthInput.TWPermitSubTitle");
            SubHeaderTextState = SubHeaderTextState.Default;
            CanNextStep = false;
        }
    }
    
    [RelayCommand]
    public async Task ValidateTakePhotoLimited()
    {
        //校验是否可以继续拍照
        if (_takePhotoOption is { CurrentValue.RestrictionEnable: true })
        {
            var counts =
                await _photoRecordService?.GetLastRecordCountAsync(this.No, _takePhotoOption.CurrentValue.IntervalTime)!;
            if (counts >= _takePhotoOption.CurrentValue.TakePhotoTimes)
            {
                var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.TakePhotoLimitedError);
                await this._dialogService?.ShowErrorAsync(message!)!;
            }
            else
            {
                NextStepCommand.Execute(typeof(NotificationViewModel));
            }
        }
        else
        {
            NextStepCommand.Execute(typeof(NotificationViewModel));
        }
    }

    protected override Task OnNextStep(Type viewModelType)
    {
        this.FlowData!.No = this.No;
        this.FlowData!.AuthType = AuthType.AuthByInputTWPermit;
        return Task.CompletedTask;
    }
}