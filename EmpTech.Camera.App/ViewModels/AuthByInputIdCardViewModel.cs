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
using EmpTech.Camera.Utils;
using EmpTech.Core.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.App.Settings.IdCard;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByInputIdCardViewModel : ViewModelBase
{
    private readonly TakePhotoRecordService? _photoRecordService;
    private readonly IOptionsMonitor<TakePhotoOption>? _takePhotoOption;
    private readonly IOptionsMonitor<IdCardOption>? _option;

    [ObservableProperty] private bool? isIdCardValid = null;

    [ObservableProperty] private string idCardNo = string.Empty;

    [ObservableProperty] private string subHeaderText = string.Empty;

    [ObservableProperty] private SubHeaderTextState subHeaderTextState = SubHeaderTextState.Default;

    public AuthByInputIdCardViewModel()
    {
        CanGoToNext = false;
        SubHeaderText = "请输入18位数身份证号码";
    }

    public AuthByInputIdCardViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        IOptionsMonitor<TakePhotoOption> takePhotoOption,
        TakePhotoRecordService takePhotoRecordService,
        IDialogService dialogService,
        IOptionsMonitor<IdCardOption> option,
        IOptionsMonitor<GeneralOption> generalOption,
        ILogger<AuthByInputIdCardViewModel> logger)
        : base(generalOption, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        _option = option;
        _takePhotoOption = takePhotoOption;
        _photoRecordService = takePhotoRecordService;
        CanGoToNext = false;
        SubHeaderText = localizationService.GetString("AuthInput.SubTitle");
    }

    protected override Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("输入身份证提示");
        return Task.CompletedTask;
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
    }

    partial void OnIsIdCardValidChanged(bool? value)
    {
        EmpTechUnity.RunOnUIThread(() =>
        {
            if (value.HasValue)
            {
                if (value.Value == true)
                {
                    SubHeaderTextState = SubHeaderTextState.Successful;
                    SubHeaderText = this.LocalizationService!.GetString("AuthInput.SubSuccessfulTitle");
                    CanGoToNext = true;
                }
                else
                {
                    SubHeaderTextState = SubHeaderTextState.Failed;
                    SubHeaderText = this.LocalizationService!.GetString("AuthInput.SubFailedTitle");
                    CanGoToNext = false;
                }
            }
            else
            {
                SubHeaderText = this.LocalizationService!.GetString("AuthInput.SubTitle");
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
        var (age, isMan) = EmpTechUnity.Parse(this.IdCardNo);
        if (this._option!.CurrentValue.MinAge > 0 && age < this._option!.CurrentValue.MinAge)
        {
            this.Logger?.LogInformation("身份证年龄限制");
            var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.IdCardAgeLimitedError);
            await this.DialogService?.ShowErrorAsync(message!)!;
            return;
        }

        //校验是否可以继续拍照
        if (_takePhotoOption is { CurrentValue.RestrictionEnable: true })
        {
            var counts =
                await _photoRecordService?.GetLastRecordCountAsync(this.IdCardNo,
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
        this.FlowData!.AuthType = AuthType.AuthByInputIdCard;
        this.FlowData!.No = this.IdCardNo;
        var (age, isMan) = EmpTechUnity.Parse(this.IdCardNo);
        this.FlowData!.Age = age;
        this.FlowData.Sex = isMan ? SexType.Man : SexType.Women;
        return Task.CompletedTask;
    }
}