using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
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

public partial class AuthByInputPassportViewModel : ViewModelBase
{
    protected IOptionsMonitor<TakePhotoOption>? TakePhotoOption { get; private set; }
    [ObservableProperty] private bool? isValid = null;

    [ObservableProperty] private string no = string.Empty;

    public AuthByInputPassportViewModel()
    {
        CanGoToNext = false;
    }

    public AuthByInputPassportViewModel(IServiceProvider provider)
        : base(provider)
    {
        TakePhotoOption = provider.GetRequiredService<IOptionsMonitor<TakePhotoOption>>();
        CanGoToNext = false;
    }

    protected override Task OnLoaded()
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
        this.FlowData!.AuthType = AuthType.AuthByInputPassport;
        this.FlowData!.No = this.No;
        await BusinessFlowService!.UpdateAuthTypeAsync(this.FlowData!.FlowId!.Value, AuthType.AuthByInputPassport);
    }
}