using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.IDCard;
using EmpTech.Camera.Service.OCR;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByScanPassportViewModel : ViewModelBase
{
    private readonly IOCRReader? _ocrReader;
    private readonly ILogger<AuthByScanIdCardViewModel>? _logger;

    public AuthByScanPassportViewModel()
    {
        this.CanNextStep = true;
        this.CanCancel = true;
        this.CanPrevStep = true;
    }

    public AuthByScanPassportViewModel(IServiceProvider serviceProvider,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        ILogger<AuthByScanIdCardViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData)
    {
        this._logger = logger;
        this.CanNextStep = true;
        this.CanCancel = true;
        this.CanPrevStep = true;
        var key = OCRConstants.MockKey;
        this._ocrReader = serviceProvider.GetRequiredKeyedService<IOCRReader>(key);
    }

    [RelayCommand]
    public async Task StartReading()
    {
        if (this._ocrReader != null)
        {
            _ = await this._ocrReader.OpenAsync();
            var idCardInfo = await this._ocrReader.ReadAsync();
            if (idCardInfo != null)
            {
                this.FlowData!.AuthType = AuthType.AuthByScanPassport;
                this.FlowData!.No = idCardInfo["zjhm"].ToString();
                this.NavigationService?.NavigateTo<NotificationViewModel>();
            }
        }
    }

    [RelayCommand]
    public async Task StopReading()
    {
        if (this._ocrReader != null)
        {
            await _ocrReader.StopAsync();
        }
    }
}