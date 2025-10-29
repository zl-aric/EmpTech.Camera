using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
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

public partial class AuthByInputPassportViewModel : ViewModelBase
{
    private readonly TakePhotoRecordService? _photoRecordService;
    private readonly IOptionsMonitor<TakePhotoOption>? _takePhotoOption;

    [ObservableProperty] private bool? isValid = null;

    [ObservableProperty] private string no = string.Empty;

    public AuthByInputPassportViewModel()
    {
        CanGoToNext = false;
    }

    public AuthByInputPassportViewModel(INavigationService navigationService,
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
    }

    protected override Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("输入护照提示");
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
                CanGoToNext = value.Value == true;
            }
            else
            {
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
        this.FlowData!.AuthType = AuthType.AuthByInputPassport;
        this.FlowData!.No = this.No;
        return Task.CompletedTask;
    }
}