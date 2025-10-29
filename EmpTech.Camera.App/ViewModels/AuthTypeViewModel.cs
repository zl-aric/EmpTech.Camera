using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthTypeViewModel : ViewModelBase
{
    public AuthTypeViewModel()
    {
        this.IsIdCard = false;
    }

    public AuthTypeViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        IDialogService dialogService,
        ILogger<AuthTypeViewModel> logger,
        FlowData flowData,
        IOptionsMonitor<GeneralOption> generalOption) :
        base(generalOption, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        this.IsIdCard = generalOption.CurrentValue.DeviceType == IdentityDeviceType.IdCardReader;
    }

    [ObservableProperty] private bool _isIdCard;

    protected override Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("选择身份认证方式提示");
        return Task.CompletedTask;
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
    }

    protected override Task OnNextStep(Type viewModelType)
    {
        this.FlowData!.AuthType = viewModelType switch
        {
            not null when viewModelType == typeof(AuthByScanIdCardViewModel) => AuthType.AuthByScanIdCard,
            not null when viewModelType == typeof(AuthByInputIdCardViewModel) => AuthType.AuthByInputIdCard,
            _ => AuthType.None
        };
        return Task.CompletedTask;
    }
}