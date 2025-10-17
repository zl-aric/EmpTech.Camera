using System;
using System.Net.Http;
using System.Net.WebSockets;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Settings.Print;
using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Printer;
using EmpTech.Camera.Service.Printer.EntrySlip;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using EmpTech.Camera.Utils.Extension;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using Polly.Timeout;
using PredicateBuilder = Polly.PredicateBuilder;

namespace EmpTech.Camera.App.ViewModels;

public partial class EntrySlipPrinterViewModel : ViewModelBase
{
    private readonly IEntrySlipPrinter? _printer;
    private readonly IOptionsMonitor<EntrySlipOption>? _option;
    private readonly ResiliencePipeline? _compositePipeline;
    private readonly IOptionsMonitor<DisWebSocketOption>? _disWebSocketOption;

    public EntrySlipPrinterViewModel()
    {
        this.CanNextStep = false;
    }

    public EntrySlipPrinterViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IServiceProvider serviceProvider,
        IOptionsMonitor<EntrySlipOption> option,
        IOptionsMonitor<DisWebSocketOption> disWebSocketOption,
        IAudioService audioService,
        FlowData flowData,
        IDialogService dialogService,
        ILogger<EntrySlipPrinterViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        this._disWebSocketOption = disWebSocketOption;
        this.CanNextStep = false;
        this._option = option;
        var key = PrinterConstants.GetEntrySlipServiceKey(option.CurrentValue.Runtime);
        this._printer = serviceProvider.GetRequiredKeyedService<IEntrySlipPrinter>(key);
    }


    [ObservableProperty] private string deviceId;
    [ObservableProperty] private string organization;
    [ObservableProperty] private string photoTypeName;
    [ObservableProperty] private string photoSerialNumber;
    [ObservableProperty] private string picPath;
    [ObservableProperty] private string name;
    [ObservableProperty] private Bitmap barcode;
    [ObservableProperty] private string photoTime;


    private ResiliencePipeline CreateCompositePipeline()
    {
        return new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions //重试2次
            {
                ShouldHandle = new PredicateBuilder()
                    .Handle<HttpRequestException>()
                    .Handle<WebSocketException>()
                    .Handle<EmpTechException>(r => r.RetryEnabled)
                    .Handle<TimeoutRejectedException>(),
                MaxRetryAttempts = _option!.CurrentValue.RetryTimes,
                DelayGenerator = (args) =>
                {
                    var delay = TimeSpan.FromSeconds(Math.Pow(2, args.AttemptNumber));
                    return ValueTask.FromResult<TimeSpan?>(delay);
                },
                OnRetry = async (args) =>
                {
                    switch (args.Outcome.Exception)
                    {
                        case HttpRequestException:
                        case WebSocketException:
                            //重启DIS服务
                            ProcessHelper.ReStartProcess(_disWebSocketOption!.CurrentValue.DisAppName);
                            if (_disWebSocketOption.CurrentValue.RestartDelayMs > 0)
                                await Task.Delay(_disWebSocketOption.CurrentValue.RestartDelayMs);
                            this.Logger?.LogWarning("凭条打印失败,原因是DIS链接异常,已经重启DIS服务,将再次尝试");
                            break;
                        default:
                            break;
                    }

                    this.Logger?.LogWarning("凭条打印失败，正在进行第 {RetryAttempt} 次重试", args.AttemptNumber + 1);
                    await ValueTask.CompletedTask;
                }
            })
            .AddTimeout(new TimeoutStrategyOptions() // 每次的超时时间为30秒
            {
                Timeout = TimeSpan.FromSeconds(30),
                OnTimeout = (args) =>
                {
                    this.Logger?.LogWarning("凭条打印失败，执行超时");
                    return ValueTask.CompletedTask;
                }
            })
            .Build();
    }

    protected override async Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("回执单领取提示");
        var dto = BuildEntrySlipPrinterDto(this.FlowData!);
        UpdateUiFromDto(dto);

        //前置检查

        //打印凭条
        await StartPrinting(dto);
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
    }

    private EntrySlipPrinterDto BuildEntrySlipPrinterDto(FlowData flowData)
    {
        var tempName = _option?.CurrentValue.NameEncrypted ?? false
            ? flowData.NameDescription
            : flowData.Name;

        return new EntrySlipPrinterDto
        {
            DeviceID = flowData.DeviceNo,
            Name4Print = string.IsNullOrWhiteSpace(tempName) ? "佚名" : tempName,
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

    public async Task StartPrinting(EntrySlipPrinterDto dto)
    {
        try
        {
            if (this._printer != null)
            {
                await this._printer.OpenAsync();
                await this._printer.PrintAsync(dto);
            }
        }
        catch (EmpTechException exception)
        {
            var message = this.LocalizationService?.GetErrorString(exception.ErrorCode);
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
        }

        this.CanNextStep = true;
    }
}