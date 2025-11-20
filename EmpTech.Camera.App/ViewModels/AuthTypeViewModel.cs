using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Enums;
using System;
using System.Threading.Tasks;
using EmpTech.Camera.Data.Enums;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthTypeViewModel : ViewModelBase
{
    public AuthTypeViewModel()
    {
        this.IsIdCard = false;
    }

    public AuthTypeViewModel(IServiceProvider serviceProvider) :
        base(serviceProvider)
    {
        this.IsIdCard = this.GeneralOption!.CurrentValue.DeviceType == IdentityDeviceType.IdCardReader;
    }

    [ObservableProperty] private bool _isIdCard;

    protected override Task OnLoaded()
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