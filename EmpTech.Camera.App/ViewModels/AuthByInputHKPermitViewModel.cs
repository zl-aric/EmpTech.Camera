using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Utils;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByInputHKPermitViewModel : ViewModelBase
{
    protected IOptionsMonitor<TakePhotoOption>? TakePhotoOption { get; private set; }

    [ObservableProperty] private bool? isValid = null;

    [ObservableProperty] private string no = string.Empty;

    [ObservableProperty] private string subHeaderText = string.Empty;

    [ObservableProperty] private SubHeaderTextState subHeaderTextState = SubHeaderTextState.Default;

    public AuthByInputHKPermitViewModel()
    {
        CanGoToNext = false;
        SubHeaderText = "请输入回乡证号码";
    }

    public AuthByInputHKPermitViewModel(IServiceProvider provider)
        : base(provider)
    {
        TakePhotoOption = provider.GetRequiredService<IOptionsMonitor<TakePhotoOption>>();
        CanGoToNext = false;
        SubHeaderText = this.LocalizationService!.GetString("AuthInput.HKPermitSubTitle");
    }

    protected override Task OnLoaded()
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
        if (TakePhotoOption is { CurrentValue.RestrictionEnable: true })
        {
            var counts =
                await TakePhotoRecordService?.GetLastRecordCountAsync(this.No,
                    TakePhotoOption.CurrentValue.IntervalTime)!;
            if (counts >= TakePhotoOption.CurrentValue.TakePhotoTimes)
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

    protected override async Task OnNextStep(Type viewModelType)
    {
        this.FlowData!.AuthType = AuthType.AuthByInputHKPermit;
        this.FlowData!.No = this.No;

        await BusinessFlowService!.UpdateAuthTypeAsync(this.FlowData!.FlowId!.Value, AuthType.AuthByInputHKPermit);
    }
}