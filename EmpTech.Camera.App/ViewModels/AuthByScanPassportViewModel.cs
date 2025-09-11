using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.OCR;
using EmpTech.Camera.Service.WorkFlow;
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

    public AuthByScanPassportViewModel(IOCRReader ocrReader,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        ILogger<AuthByScanIdCardViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData)
    {
        this._ocrReader = ocrReader;
        this._logger = logger;
        this.CanNextStep = true;
        this.CanCancel = true;
        this.CanPrevStep = true;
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
                this.FlowData!.IdCardNo = idCardInfo["zjhm"].ToString();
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