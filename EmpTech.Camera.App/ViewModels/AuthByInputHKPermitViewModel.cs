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
using System;
using System.Threading.Tasks;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByInputHKPermitViewModel : ViewModelBase
{
    private readonly TakePhotoRecordService? _photoRecordService;
    private readonly IOptionsMonitor<TakePhotoOption>? _takePhotoOption;

    [ObservableProperty] private bool? isValid = null;

    [ObservableProperty] private string no = string.Empty;

    [ObservableProperty] private string subHeaderText = string.Empty;

    [ObservableProperty] private SubHeaderTextState subHeaderTextState = SubHeaderTextState.Default;

    public AuthByInputHKPermitViewModel()
    {
        CanGoToNext = false;
        SubHeaderText = "请输入回乡证号码";
    }

    public AuthByInputHKPermitViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        IOptionsMonitor<TakePhotoOption> takePhotoOption,
        IOptionsMonitor<GeneralOption> generalOption,
        TakePhotoRecordService takePhotoRecordService,
        IDialogService dialogService,
        ILogger<AuthByInputIdCardViewModel> logger)
        : base(generalOption, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        _takePhotoOption = takePhotoOption;
        _photoRecordService = takePhotoRecordService;
        CanGoToNext = false;
        SubHeaderText = localizationService.GetString("AuthInput.HKPermitSubTitle");
    }

    protected override Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("输入回乡证提示");
        return Task.CompletedTask;
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
    }

    partial void OnIsValidChanged(bool? value)
    {
        EmpTechUnity.RunOnUIThread(() =>
        {
            if (value.HasValue)
            {
                if (value.Value == true)
                {
                    SubHeaderTextState = SubHeaderTextState.Successful;
                    SubHeaderText = this.LocalizationService!.GetString("AuthInput.HKPermitSuccessfulSubTitle");
                    CanGoToNext = true;
                }
                else
                {
                    SubHeaderTextState = SubHeaderTextState.Failed;
                    SubHeaderText = this.LocalizationService!.GetString("AuthInput.HKPermitFailedSubTitle");
                    CanGoToNext = false;
                }
            }
            else
            {
                SubHeaderText = this.LocalizationService!.GetString("AuthInput.HKPermitSubTitle");
                SubHeaderTextState = SubHeaderTextState.Default;
                CanGoToNext = false;
            }
        });
    }

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(ValidateTakePhotoLimitedCommand))]
    private bool canGoToNext = false;

    [RelayCommand(CanExecute = nameof(CanGoToNext))]
    public async Task ValidateTakePhotoLimited()
    {
        //校验是否可以继续拍照
        if (_takePhotoOption is { CurrentValue.RestrictionEnable: true })
        {
            var counts =
                await _photoRecordService?.GetLastRecordCountAsync(this.No,
                    _takePhotoOption.CurrentValue.IntervalTime)!;
            if (counts >= _takePhotoOption.CurrentValue.TakePhotoTimes)
            {
                var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.TakePhotoLimitedError);
                await this.DialogService?.ShowErrorAsync(message!)!;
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
        this.FlowData!.AuthType = AuthType.AuthByInputHKPermit;
        this.FlowData!.No = this.No;
        return Task.CompletedTask;
    }
}