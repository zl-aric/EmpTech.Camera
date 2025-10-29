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
using System.Linq;
using System.Net.Http;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EmpTech.Camera.App.Settings.General;
using EmpTech.DisIOControl;
using PredicateBuilder = Polly.PredicateBuilder;

namespace EmpTech.Camera.App.ViewModels;

public partial class EntrySlipPrinterViewModel : ViewModelBase
{
    private readonly IPrinter? _printer;
    private readonly IOptionsMonitor<EntrySlipExtenOption>? _option;
    private readonly ResiliencePipeline? _compositePipeline;
    private readonly IOptionsMonitor<DisWebSocketExtenOption>? _disWebSocketOption;
    private readonly IIOControl? _ioControl;
    private CancellationTokenSource? _cts;

    //凭条打印机可以被人工处理的异常码
    private string[] enableManualErrors = ["14299601", "14299602", "14299603", "14299604", "14299606"];

    public EntrySlipPrinterViewModel()
    {
        this.CanNextStep = false;
    }

    public EntrySlipPrinterViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IServiceProvider serviceProvider,
        IOptionsMonitor<EntrySlipExtenOption> option,
        IOptionsMonitor<GeneralOption> generalOption,
        IOptionsMonitor<DisWebSocketExtenOption> disWebSocketOption,
        IAudioService audioService,
        FlowData flowData,
        IDialogService dialogService,
        ILogger<EntrySlipPrinterViewModel> logger)
        : base(generalOption, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        this._cts = new CancellationTokenSource();
        this._disWebSocketOption = disWebSocketOption;
        this.CanNextStep = false;
        this._option = option;
        this._compositePipeline = CreateCompositePipeline();

        var ioKey = IOControlConstants.GetServiceKey(generalOption.CurrentValue.IOControlRuntime);
        this._ioControl = serviceProvider.GetRequiredKeyedService<IIOControl>(ioKey);

        var key = EntrySlipPrinterConstants.GetEntrySlipServiceKey(option.CurrentValue.Runtime);
        this._printer = serviceProvider.GetRequiredKeyedService<IPrinter>(key);
    }

    [ObservableProperty] private string deviceId;
    [ObservableProperty] private string organization;
    [ObservableProperty] private string photoTypeName;
    [ObservableProperty] private string photoSerialNumber;
    [ObservableProperty] private string picPath;
    [ObservableProperty] private string name;
    [ObservableProperty] private Bitmap barcode;
    [ObservableProperty] private string photoTime;

    public async Task LedOperationAsync(bool on)
    {
        try
        {
            var ledIndex = _option?.CurrentValue.LedIndex;
            if (ledIndex == null) return;
            if (_ioControl == null) return;
            if (on)
                await this._ioControl.OpenLedAsync([new LedOperationModel() { Index = ledIndex.Value }]);
            else
                await this._ioControl.CloseLedAsync([new LedOperationModel() { Index = ledIndex.Value }]);
        }
        catch (Exception e)
        {
            this.Logger?.LogWarning("操作Led灯失败,忽略该错误");
        }
    }

    private ResiliencePipeline CreateCompositePipeline()
    {
        var builder = new ResiliencePipelineBuilder();
        if (_option!.CurrentValue.RetryTimes <= 0) return builder.Build();
        builder.AddRetry(new RetryStrategyOptions //重试2次
        {
            ShouldHandle = new PredicateBuilder()
                .Handle<HttpRequestException>()
                .Handle<WebSocketException>()
                .Handle<EmpTechException>(r => r.RetryEnabled
                                               || enableManualErrors.Contains(r.ErrorCode))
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
                        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                        {
                            ProcessHelper.ReStartDisServiceOnLinux(_disWebSocketOption!.CurrentValue.DisAppName);
                            if (_disWebSocketOption.CurrentValue.RestartDelayMs > 0)
                                await Task.Delay(_disWebSocketOption.CurrentValue.RestartDelayMs * 1000);
                        }
                        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                        {
                            ProcessHelper.ReStartDisServiceOnWindows(_disWebSocketOption!.CurrentValue.DisAppName);
                            if (_disWebSocketOption.CurrentValue.RestartDelayMs > 0)
                                await Task.Delay(_disWebSocketOption.CurrentValue.RestartDelayMs * 1000);
                        }

                        this.Logger?.LogWarning("凭条打印失败，原因是DIS服务链接异常,已经重启DIS服务,将再次尝试");
                        break;
                    case EmpTechException exception:
                        if (enableManualErrors.Contains(exception.ErrorCode))
                        {
                            var message = LocalizationService?.GetErrorString(exception.ErrorCode) ?? exception.Message;
                            var result = await DialogService?.ShowRetryAsync(message, MessageDialogType.Error);
                            if (result != DialogResult.Yes) //跳过凭条打印
                                throw new SkipException();
                        }

                        break;
                }

                this.Logger?.LogWarning("凭条打印失败，正在进行第 {RetryAttempt} 次重试", args.AttemptNumber + 1);
                await ValueTask.CompletedTask;
            }
        });

        return builder.Build();
    }

    protected override async Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("回执单领取提示");
        if (this.FlowData != null)
        {
            var dto = BuildEntrySlipPrinterDto(this.FlowData);
            UpdateUiFromDto(dto);
            //打印凭条
            await LedOperationAsync(true);
            await StartPrinting(dto);
        }
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
        await LedOperationAsync(false);
        if (_cts != null)
            await this._cts.CancelAsync();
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
            PicPath = flowData.SelectedPhoto.PhotoPath
        };
    }

    private void UpdateUiFromDto(EntrySlipPrinterModel dto)
    {
        DeviceId = dto.DeviceID;
        Name = dto.Name4Print;
        Organization = dto.Organization;
        PhotoTypeName = dto.PhotoTypeName;
        PhotoSerialNumber = dto.PhotoSerialNumber;
        PicPath = dto.PicPath;
        Barcode = EmpTechUnity.GenerateQRCode(PhotoSerialNumber, 150, 150);
        PhotoTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
    }

    public async Task StartPrinting(EntrySlipPrinterModel dto)
    {
        try
        {
            if (this._printer != null && _compositePipeline != null)
            {
                // 复制到局部变量，避免闭包和空引用警告
                await _compositePipeline.ExecuteAsync(async token => await this._printer!.PrintByEclAsync(dto),
                    _cts?.Token ?? CancellationToken.None);
            }

            if (_option!.CurrentValue.PrintTime > 0)
                await Task.Delay(_option!.CurrentValue.PrintTime * 1000);
        }
        catch (OperationCanceledException)
        {
            this.Logger?.LogInformation("凭条打印失败，指令被取消,请忽略");
        }
        catch (SkipException)
        {
            this.Logger?.LogInformation("凭条打印失败,跳过打印,继续下一步");
        }
        catch (EmpTechException ex)
        {
            this.Logger?.LogError(ex.ToString());
            var message = this.LocalizationService?.GetErrorString(ex.ErrorCode);
            if (!string.IsNullOrEmpty(message) && this.DialogService != null)
                await this.DialogService.ShowErrorAsync(message);
        }
        catch (Exception ex)
        {
            this.Logger?.LogError(ex.ToString());
            var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.SystemError);
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
        }

        //不管打印成功与否都需要可以进入下一步,不影响主流程
        this.CanNextStep = true;
    }
}