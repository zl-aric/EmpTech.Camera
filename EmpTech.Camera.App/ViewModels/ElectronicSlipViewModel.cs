using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Print;
using EmpTech.Camera.App.Settings.DisWebSocket;
using EmpTech.Camera.App.Settings.SlipPrint;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using EmpTech.Core.Exceptions;
using EmpTech.Core.Extension;
using EmpTech.DisService;
using EmpTech.Printer.Abstractions;
using EmpTech.Printer.DisEntrySlipPrint;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using Polly.Timeout;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.App.Timer;
using EmpTech.DisIOControl;
using PredicateBuilder = Polly.PredicateBuilder;

namespace EmpTech.Camera.App.ViewModels;

public partial class ElectronicSlipViewModel : ViewModelBase
{
    private MessengerCountdownTimer? _timer;
    private readonly IOptionsMonitor<EntrySlipExtenOption>? _option;

    public ElectronicSlipViewModel()
    {
        this.CanNextStep = false;
        DeviceId = "测试";
        Name = "测试";
        Organization = "测试组织结构";
        PhotoTypeName = "出入境";
        PhotoSerialNumber = "1293132131";
        PicPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testphoto.jpg");
        Barcode = EmpTechUnity.GenerateBarcode(PhotoSerialNumber, 300, 150);
        QrCode = EmpTechUnity.GenerateQRCode(PhotoSerialNumber, 150, 150);
        PhotoTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
    }

    public ElectronicSlipViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IOptionsMonitor<GeneralOption> generalOption,
        IOptionsMonitor<EntrySlipExtenOption> slipOption,
        IAudioService audioService,
        FlowData flowData,
        IDialogService dialogService,
        ILogger<EntrySlipPrinterViewModel> logger)
        : base(generalOption, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        this.CanNextStep = false;
        this._option = slipOption;
    }

    [ObservableProperty] private string deviceId;
    [ObservableProperty] private string organization;
    [ObservableProperty] private string photoTypeName;
    [ObservableProperty] private string photoSerialNumber;
    [ObservableProperty] private string picPath;
    [ObservableProperty] private string name;
    [ObservableProperty] private Bitmap barcode;
    [ObservableProperty] private Bitmap qrCode;
    [ObservableProperty] private string photoTime;


    protected override Task OnLoaded()
    {
        AudioService?.PlayAsync("电子回执单拍摄提示");

        if (this.FlowData != null)
        {
            var dto = BuildEntrySlipPrinterDto(this.FlowData);
            UpdateUiFromDto(dto);
        }

        StartCountdown();
        return Task.CompletedTask;
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
        _timer?.Stop();
        _timer = null;
    }

    private EntrySlipPrinterModel BuildEntrySlipPrinterDto(FlowData flowData)
    {
        var tempName = _option?.CurrentValue.NameEncrypted ?? false
            ? flowData.NameDescription
            : flowData.Name;

        var unknownuername = this.LocalizationService?.GetString("EntrySlipPrinter.UnKnownUser") ?? string.Empty;
        var businessType =
            this.LocalizationService?.GetString($"EntrySlipPrinter.{flowData.BusinessType.ToString()}") ?? string.Empty;
        return new EntrySlipPrinterModel
        {
            DeviceID = this.GeneralOption!.CurrentValue.DeviceNo,
            Name4Print = string.IsNullOrWhiteSpace(tempName) ? unknownuername : tempName,
            Organization = this.GeneralOption.CurrentValue.Organization,
            PhotoTypeName = businessType,
            PhotoSerialNumber = flowData.Flag ? flowData.BusinessNo : flowData.NoDescription,
            PhotoBusinessNo = flowData.BusinessNo,
            PicPath = flowData.SelectedPhoto.PhotoPath
        };
    }

    [ObservableProperty] private string buttonReadContent = string.Empty;

    private void StartCountdown()
    {
        var countdown = 10;
        _timer = new MessengerCountdownTimer(countdown);

        _timer.Tick += async (sender, remaining) =>
        {
            EmpTechUnity.RunOnUIThread(() =>
            {
                var readText = GetLocalizedString("Button.GetSlip");
                ButtonReadContent = string.Format(readText, remaining);
            });
        };
        _timer.Expired += (_, _) =>
        {
            EmpTechUnity.RunOnUIThread(() =>
            {
                var readText = GetLocalizedString("Button.GetSlip2");
                ButtonReadContent = readText;
                CanNextStep = true;
            });
        };

        _timer.Start();
        EmpTechUnity.RunOnUIThread(() =>
        {
            var readText = GetLocalizedString("Button.GetSlip");
            ButtonReadContent = string.Format(readText, countdown);
        });
    }

    private void UpdateUiFromDto(EntrySlipPrinterModel dto)
    {
        DeviceId = dto.DeviceID;
        Name = dto.Name4Print;
        Organization = dto.Organization;
        PhotoTypeName = dto.PhotoTypeName;
        PhotoSerialNumber = dto.PhotoSerialNumber;
        PicPath = dto.PicPath;
        Barcode = EmpTechUnity.GenerateBarcode(PhotoSerialNumber, 300, 150);
        QrCode = EmpTechUnity.GenerateQRCode(PhotoSerialNumber, 150, 150);
        PhotoTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
    }
}