using System;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Settings.Print;
using EmpTech.Camera.Service.Printer;
using EmpTech.Camera.Service.Printer.EntrySlip;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Extension;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.App.ViewModels;

public partial class EntrySlipPrinterViewModel : ViewModelBase
{
    private readonly IEntrySlipPrinter? _printer;
    private readonly IOptionsMonitor<PrintOption>? _option;

    public EntrySlipPrinterViewModel()
    {
        this.SubTitle = "请领取回执";
        this.CanNextStep = false;
    }

    public EntrySlipPrinterViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IServiceProvider serviceProvider,
        IOptionsMonitor<PrintOption> option,
        IAudioService audioService,
        FlowData flowData,
        IDialogService dialogService,
        ILogger<EntrySlipPrinterViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        this.CanNextStep = false;
        this._option = option;
        var key = PrinterConstants.GetEntrySlipServiceKey(option.CurrentValue.EntrySlipRuntime);
        this._printer = serviceProvider.GetRequiredKeyedService<IEntrySlipPrinter>(key);
        this.SubTitle = this.LocalizationService!.GetString("EntrySlipPrinter.PrintingTitle");
    }

    [ObservableProperty] private bool isPrinting = true;
    [ObservableProperty] private string subTitle;
    [ObservableProperty] private string deviceId;
    [ObservableProperty] private string organization;
    [ObservableProperty] private string photoTypeName;
    [ObservableProperty] private string photoSerialNumber;
    [ObservableProperty] private string picPath;
    [ObservableProperty] private string name;
    [ObservableProperty] private Bitmap barcode;
    [ObservableProperty] private string photoTime;

    protected override Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("回执单领取提示");
        return Task.CompletedTask;
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
    }
    
    private EntrySlipPrinterDto BuildEntrySlipPrinterDto(FlowData flowData)
    {
        var name = _option!.CurrentValue.NameEncrypted
            ? flowData.NameDescription
            : flowData.Name;

        return new EntrySlipPrinterDto
        {
            DeviceID = flowData.DeviceNo,
            Name4Print = string.IsNullOrWhiteSpace(name) ? "佚名" : name,
            Organization = flowData.Organization,
            PhotoTypeName = flowData.BusinessType.GetDescription(),
            PhotoSerialNumber = flowData.BusinessNo,
            PicPath = flowData.SelectedPhoto.PhotoPath
        };
    }

    private void UpdateUiFromDto(EntrySlipPrinterDto dto)
    {
        DeviceId = dto.DeviceID;
        Name = dto.Name4Print;
        Organization = dto.Organization;
        PhotoTypeName = dto.PhotoTypeName;
        PhotoSerialNumber = dto.PhotoSerialNumber;
        PicPath = dto.PicPath;
        Barcode = EmpTechUnity.GenerateBarcode(PhotoSerialNumber, 220, 50);
        PhotoTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
    }

    [RelayCommand]
    public async Task StartPrinting()
    {
        this.SubTitle = this.LocalizationService?.GetString("EntrySlipPrinter.PrintingTitle");
        this.IsPrinting = true;
        if (this._printer != null)
        {
            var dto = BuildEntrySlipPrinterDto(this.FlowData!);
            UpdateUiFromDto(dto);
            await this._printer!.PrintAsync(dto);
        }

        this.CanNextStep = true;
        this.SubTitle = this.LocalizationService?.GetString("EntrySlipPrinter.PrintedTitle");
        this.IsPrinting = false;
    }
}