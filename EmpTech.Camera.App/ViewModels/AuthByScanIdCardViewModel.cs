using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.IDCard;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByScanIdCardViewModel : ViewModelBase
{
    private readonly IIdCardReader? _idCardReader;
    private readonly ILogger<AuthByScanIdCardViewModel>? _logger;

    public AuthByScanIdCardViewModel()
    {
        this.CanNextStep = true;
    }

    public AuthByScanIdCardViewModel(IIdCardReader idCardReader,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        ILogger<AuthByScanIdCardViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData)
    {
        this._idCardReader = idCardReader;
        this._logger = logger;
        this.CanNextStep = true;
    }

    [RelayCommand]
    public async Task StartReading()
    {
        try
        {
            if (this._idCardReader != null)
            {
                var opened = await this._idCardReader.OpenAsync();
                if (!opened) return;
                var idCardInfo = await this._idCardReader.ReadAsync();
                if (idCardInfo != null)
                {
                    this.FlowData!.AuthType = AuthType.AuthByScanIdCard;
                    this.FlowData!.No = idCardInfo.No;
                    this.FlowData.Name = idCardInfo.Name;
                    var (age, isMan) = EmpTechUnity.Parse(idCardInfo.No);
                    this.FlowData!.Age = age;
                    this.FlowData.Sex = isMan ? SexType.Man : SexType.Women;
                    this.NavigationService?.NavigateTo<NotificationViewModel>();
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    [RelayCommand]
    public async Task StopReading()
    {
        try
        {
            if (this._idCardReader != null)
            {
                await _idCardReader.StopAsync();
                await _idCardReader.CloseAsync();
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}