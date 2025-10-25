using System;
using System.Linq;
using System.Net.NetworkInformation;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.Logic;
using EmpTech.DisPhotoCapture;
using EmpTech.HXWebService;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.ViewModels;

public partial class BusinessTypeSelectViewModel : ViewModelBase
{
    private readonly IOptionsMonitor<GeneralOption>? _option;
    private readonly BusinessNoRecordService? _noRecordService;
    private readonly HXWebServiceWrapper? _hxWebServiceWrapper;
    private readonly IPhotoCaptureService? _photoCaptureService;

    public BusinessTypeSelectViewModel()
    {
        ShowExitAndEntry = true;
        ShowIDCard = true;
        ShowSocialInsuranceCard = true;
        ShowDrivingLicence = true;
    }

    public BusinessTypeSelectViewModel(
        IServiceProvider serviceProvider,
        IOptionsMonitor<TakePhotoOption> photoOption,
        IDialogService dialogService,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IOptionsMonitor<GeneralOption> option,
        BusinessNoRecordService businessNoRecordService,
        ILogger<BusinessTypeSelectViewModel> logger,
        HXWebServiceWrapper hxWebServiceWrapper,
        FlowData flowData,
        IAudioService audioService) :
        base(navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        _hxWebServiceWrapper = hxWebServiceWrapper;
        _noRecordService = businessNoRecordService;
        _option = option;
        ChangeBusinessType();
        var key = PhotoCaptureConstants.GetServiceKey(photoOption.CurrentValue.Runtime);
        this._photoCaptureService = serviceProvider.GetRequiredKeyedService<IPhotoCaptureService>(key);
    }

    private void ChangeBusinessType()
    {
        if (_option == null) return;
        if (_option.CurrentValue.BusinessType.HasFlag(BusinessType.ExitAndEntry))
            ShowExitAndEntry = true;
        if (_option.CurrentValue.BusinessType.HasFlag(BusinessType.DrivingLicence))
            ShowDrivingLicence = true;
        if (_option.CurrentValue.BusinessType.HasFlag(BusinessType.IDCard))
            ShowIDCard = true;
        if (_option.CurrentValue.BusinessType.HasFlag(BusinessType.SocialInsuranceCard))
            ShowSocialInsuranceCard = true;
    }

    public bool ShowExitAndEntry { get; set; }
    public bool ShowIDCard { get; set; }
    public bool ShowSocialInsuranceCard { get; set; }

    public bool ShowDrivingLicence { get; set; }

    [RelayCommand]
    private async Task SelectBusinessType(BusinessType type)
    {
        SyncActivityContext();

        this.Logger?.LogInformation("用户选择: {S}", type.ToString());
        this.FlowData!.BusinessType = type;
        //生成唯一的业务编号
        var (successed, businessNo) = await GenBusinessNo();
        this.FlowData!.SetBusinessNo(successed, businessNo);

        //在这儿初始化相机
        await _photoCaptureService.InitAsync();
        
        CanNextStep = true;
        this.NavigationService!.NavigateTo(this._option!.CurrentValue.DeviceType == IdentityDeviceType.IdCardReader
            ? typeof(AuthByScanIdCardViewModel)
            : typeof(AuthByScanPassportViewModel));
    }

    private async Task<(bool successed, string businessNo)> GenBusinessNo()
    {
        var businessNo = Guid.NewGuid().ToString().Split('-').Last();
        if (_option == null) return (false, businessNo);
        switch (_option.CurrentValue.BusinessNoType)
        {
            case BusinessNoType.Custom:
                var key = DateTime.Now.ToString("yyyyMMdd");
                businessNo =
                    $"X{_option.CurrentValue.DeviceNo[^4..]}{key}{await _noRecordService!.GetNewNoAsync(key):D4}";
                return (true, businessNo);
            case BusinessNoType.DocumentNo:
                //通过输入的证件号码替换业务编号
                return (false, businessNo);
            case BusinessNoType.GetByHx:
                //调用航信接口
                businessNo = await _hxWebServiceWrapper!.GetBusinessNoAsync(_option.CurrentValue.Prefix,
                    _option.CurrentValue.AreaCode);
                return (true, businessNo);
        }

        return (false, businessNo);
    }

    [RelayCommand]
    private async Task ChangeLanguage()
    {
        SyncActivityContext();
        var result = await this.DialogService!.ShowDialogAsync<LangChangedDialogModel>();
        this.Logger?.LogInformation("系统语言切换到: {S}", this.LocalizationService?.CurrentCulture.Name);
    }
}