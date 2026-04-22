using System;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Settings.SlipPrint;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Utils;
using EmpTech.HXWebService;
using EmpTech.Printer.Abstractions;
using EmpTech.Printer.DisEntrySlipPrint;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.ViewModels;

public partial class BusinessTypeSingleViewModel : ViewModelBase
{
    private readonly IPrinter? _entrySlipPrinter;
    private readonly BusinessNoRecordService? _noRecordService;
    private readonly IHXWebService? _hxWebService;

    protected IOptionsMonitor<EntrySlipExtenOption>? EntrySlipExtenOption { get; private set; }

    public BusinessTypeSingleViewModel()
    {
        NeedRecorded = false;
    }

    public BusinessTypeSingleViewModel(IServiceProvider provider) : base(provider)
    {
        NeedRecorded = false;
        EntrySlipExtenOption = provider.GetRequiredService<IOptionsMonitor<EntrySlipExtenOption>>();
        var hXKey = HXWebServiceConstants.GetServiceKey(GeneralOption!.CurrentValue.HXWebServiceRuntime);
        _hxWebService = provider.GetRequiredKeyedService<IHXWebService>(hXKey);
        var entrySlipKey = EntrySlipPrinterConstants.GetEntrySlipServiceKey(EntrySlipExtenOption.CurrentValue.Runtime);
        this._entrySlipPrinter = provider.GetRequiredKeyedService<IPrinter>(entrySlipKey);
        _noRecordService = provider.GetRequiredService<BusinessNoRecordService>();
    }

    protected override async Task OnLoaded()
    {
        await DescriptionUpdate();
    }

    private Task DescriptionUpdate()
    {
        var key = "";
        if (this.BTypeOption == null) return Task.CompletedTask;
        switch (this.BTypeOption.CurrentValue.BusinessType)
        {
            case BusinessType.ExitAndEntry:
                key = "BusinessType.ExitAndEntryDescription";
                break;
            case BusinessType.IDCard:
                key = "BusinessType.IDCardDescription";
                break;
            case BusinessType.DriverLicense:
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
        (this.LocalActivity, this.FlowData) = this.NavigationService!.StartNewFlow();
        SyncActivityContext();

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

        if (this.GeneralOption!.CurrentValue.CaptureMode == CaptureMode.Single)
        {
            this.Logger?.LogInformation("单功能照相,用户选择: {S}", this.BTypeOption!.CurrentValue.BusinessType.ToString());
            this.FlowData!.BusinessType = this.BTypeOption!.CurrentValue.BusinessType;
        }
        else
        {
            this.Logger?.LogInformation("多功能照相,使用默认主业务类型: {S}", this.BTypeOption!.CurrentValue.DefaultBusinessType.ToString());
            this.FlowData!.BusinessType = this.BTypeOption!.CurrentValue.DefaultBusinessType;
        }

        this.FlowData!.FlowId =
            await this.BusinessFlowService!.StartFlowAsync(AuthType.None,
                this.BTypeOption!.CurrentValue.BusinessType);
        //生成唯一的业务编号
        var (successed, businessNo) = await GenBusinessNo();
        this.FlowData!.SetBusinessNo(successed, businessNo);
        EmpTechUnity.RunOnUIThread(() => { CanNextStep = true; });

        if (LocalizationService!.CurrentCulture.Name == "zh")
        {
            await this.NavigationService!.NavigateToAsync(
                this.GeneralOption!.CurrentValue.DeviceType == IdentityDeviceType.IdCardReader
                    ? typeof(AuthByScanIdCardViewModel)
                    : typeof(AuthByScanPassportViewModel));
        }
        else
        {
            if (this.GeneralOption!.CurrentValue.DeviceType == IdentityDeviceType.OCRReader)
            {
                //非中文条件下，有护照阅读器 进入护照阅读器页面
                await this.NavigationService!.NavigateToAsync<AuthByScanPassportViewModel>();
            }
            else
            {
                //非中文条件下，无护照阅读器，直接进入 其他认证方式选择页面
                await this.NavigationService!.NavigateToAsync<AuthTypeViewModel>();
            }
        }
    }

    private async Task<(bool successed, string businessNo)> GenBusinessNo()
    {
        var businessNo = Guid.NewGuid().ToString().Split('-').Last();
        if (this.BTypeOption == null) return (false, businessNo);
        switch (this.BTypeOption.CurrentValue.BusinessNoType)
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
                businessNo = await _hxWebService!.GetBusinessNoAsync(this.BTypeOption.CurrentValue.Prefix,
                    this.BTypeOption.CurrentValue.AreaCode);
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