using System;
using System.Linq;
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
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Settings.SlipPrint;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Utils;
using EmpTech.Core.Exceptions;
using EmpTech.HXWebService;
using EmpTech.LicenseVerification;
using EmpTech.Printer.Abstractions;
using EmpTech.Printer.DisEntrySlipPrint;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.ViewModels;

public partial class BusinessTypeSingleViewModel : ViewModelBase
{
    private readonly IPrinter? _entrySlipPrinter;
    private readonly BusinessNoRecordService? _noRecordService;
    private readonly IHXWebService? _hxWebService;
    private readonly ILicenseValidator? _licenseValidator;

    public BusinessTypeSingleViewModel()
    {
    }

    public BusinessTypeSingleViewModel(IServiceProvider serviceProvider,
        ILicenseValidator licenseValidator,
        IDialogService dialogService,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IOptionsMonitor<GeneralOption> option,
        IOptionsMonitor<EntrySlipExtenOption> entrySlipExtenOption,
        BusinessNoRecordService businessNoRecordService,
        ILogger<BusinessTypeSingleViewModel> logger,
        FlowData flowData,
        IAudioService audioService) :
        base(option, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        this._licenseValidator = licenseValidator;
        
        var key= HXWebServiceConstants.GetServiceKey(option.CurrentValue.HXWebServiceRuntime);
        _hxWebService = serviceProvider.GetRequiredKeyedService<IHXWebService>(key);
        _noRecordService = businessNoRecordService;
        
        var entrySlipKey = EntrySlipPrinterConstants.GetEntrySlipServiceKey(entrySlipExtenOption.CurrentValue.Runtime);
        this._entrySlipPrinter = serviceProvider.GetRequiredKeyedService<IPrinter>(entrySlipKey);
    }

    protected override async Task OnAttachedToVisualTree()
    {
        await DescriptionUpdate();
    }

    private Task DescriptionUpdate()
    {
        var key = "";
        if (this.GeneralOption == null) return Task.CompletedTask;
        switch (this.GeneralOption.CurrentValue.BusinessType)
        {
            case BusinessType.ExitAndEntry:
                key = "BusinessType.ExitAndEntryDescription";
                break;
            case BusinessType.IDCard:
                key = "BusinessType.IDCardDescription";
                break;
            case BusinessType.DrivingLicence:
                key = "BusinessType.DrivingLicenceDescription";
                break;
            case BusinessType.SocialInsuranceCard:
                key = "BusinessType.SocialInsuranceCardDescription";
                break;
            default:
                break;
        }

        Description = this.LocalizationService?.GetString(key);
        return Task.CompletedTask;
    }

    [ObservableProperty] private string description;

    [RelayCommand]
    private async Task SelectBusinessType()
    {
        SyncActivityContext();
        
        //系统授权校验
        if (_licenseValidator != null)
        {
            var validateLicenseResult = _licenseValidator.ValidateLicenseFile();
            if (!validateLicenseResult)
            {
                var message = LocalizationService!.GetErrorString("ValidateLicenseFailed");
                await DialogService!.ShowErrorAsync(message);
                return;
            }
        }
        
        //凭条打印机前置检查
        var (checkResult, errorCode) = await _entrySlipPrinter!.HealthCheckAsync();
        if (checkResult)
            this.FlowData!.EntrySlipEnablePrint = true;
        else
        {
            var unKnownKey = "EntrySlipPrinterCheck.UnKnownCode";
            var key = string.IsNullOrEmpty(errorCode) ? unKnownKey : $"EntrySlipPrinterCheck.{errorCode}";
            var message = LocalizationService!.GetString(key);
            if (message == key)
                message = LocalizationService!.GetString(unKnownKey);
            var yesButtonText = LocalizationService!.GetString("EntrySlipPrinterCheck.YesButton");
            var noButtonText = LocalizationService!.GetString("EntrySlipPrinterCheck.NoButton");
            var result = await DialogService!.ShowConfirmAsync(message, MessageDialogType.Warning,
                yesButtonText, noButtonText, MessageDialogButtonType.YesOrNo);
            if (result == DialogResult.No)
                return;
        }
        
        this.Logger?.LogInformation("用户选择: {S}", this.GeneralOption!.CurrentValue.BusinessType.ToString());
        this.FlowData!.BusinessType = this.GeneralOption!.CurrentValue.BusinessType;
        //生成唯一的业务编号
        var (successed, businessNo) = await GenBusinessNo();
        this.FlowData!.SetBusinessNo(successed, businessNo);
        EmpTechUnity.RunOnUIThread(() => { CanNextStep = true; });
      
        if (LocalizationService!.CurrentCulture.Name == "zh")
        {
            this.NavigationService!.NavigateTo(
                this.GeneralOption!.CurrentValue.DeviceType == IdentityDeviceType.IdCardReader
                    ? typeof(AuthByScanIdCardViewModel)
                    : typeof(AuthByScanPassportViewModel));
        }
        else
        {
         
            if (this.GeneralOption!.CurrentValue.DeviceType == IdentityDeviceType.OCRReader)
            {
                //非中文条件下，有护照阅读器 进入护照阅读器页面
                this.NavigationService!.NavigateTo<AuthByScanPassportViewModel>();
            }
            else
            {
                //非中文条件下，无护照阅读器，直接进入 其他认证方式选择页面
                this.NavigationService!.NavigateTo<AuthTypeViewModel>();
            }
        }
    }

    private async Task<(bool successed, string businessNo)> GenBusinessNo()
    {
        var businessNo = Guid.NewGuid().ToString().Split('-').Last();
        if (this.GeneralOption == null) return (false, businessNo);
        switch (this.GeneralOption.CurrentValue.BusinessNoType)
        {
            case BusinessNoType.Custom:
                var key = DateTime.Now.ToString("yyMMdd");
                businessNo =
                    $"X{this.GeneralOption.CurrentValue.DeviceNo[^4..]}{key}{await _noRecordService!.GetNewNoAsync(key):D4}";
                return (true, businessNo);
            case BusinessNoType.DocumentNo:
                //通过输入的证件号码替换业务编号
                return (false, businessNo);
            case BusinessNoType.GetByHx:
                //调用航信接口
                businessNo = await _hxWebService!.GetBusinessNoAsync(this.GeneralOption.CurrentValue.Prefix,
                    this.GeneralOption.CurrentValue.AreaCode);
                return (true, businessNo);
        }

        return (false, businessNo);
    }

    [RelayCommand]
    private async Task ChangeLanguage()
    {
        SyncActivityContext();
        var currentLanguage = this.LocalizationService!.CurrentCulture.Name;
        switch (currentLanguage)
        {
            case "zh":
            {
                this.LocalizationService!.ChangeLanguage("en");
                var result = await this.DialogService!.ShowDialogAsync<LangChangedDialogModel>();
                if (result == DialogResult.No)
                    this.LocalizationService!.ChangeLanguage("zh");
                this.Logger?.LogInformation("系统语言切换到: {S}", this.LocalizationService?.CurrentCulture.Name);
                break;
            }
            case "en":
            {
                this.LocalizationService!.ChangeLanguage("zh");
                var result = await this.DialogService!.ShowDialogAsync<LangChangedDialogModel>();
                if (result == DialogResult.No)
                    this.LocalizationService!.ChangeLanguage("en");
                this.Logger?.LogInformation("系统语言切换到: {S}", this.LocalizationService?.CurrentCulture.Name);
                break;
            }
        }

        await DescriptionUpdate();
    }
}