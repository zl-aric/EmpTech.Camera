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
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Service.Logic;
using EmpTech.DisIOControl;
using Newtonsoft.Json;
using PredicateBuilder = Polly.PredicateBuilder;

namespace EmpTech.Camera.App.ViewModels;

public partial class EntrySlipPrinterViewModel : ViewModelBase
{
    private long _eventId;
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

    public EntrySlipPrinterViewModel(IServiceProvider provider)
        : base(provider)
    {
        this._cts = new CancellationTokenSource();
        this._disWebSocketOption = provider.GetRequiredService<IOptionsMonitor<DisWebSocketExtenOption>>();
        this.CanNextStep = false;
        this._option = provider.GetRequiredService<IOptionsMonitor<EntrySlipExtenOption>>();
        this._compositePipeline = CreateCompositePipeline();

        var ioKey = IOControlConstants.GetServiceKey(GeneralOption!.CurrentValue.IOControlRuntime);
        this._ioControl = provider.GetRequiredKeyedService<IIOControl>(ioKey);

        var key = EntrySlipPrinterConstants.GetEntrySlipServiceKey(_option.CurrentValue.Runtime);
        this._printer = provider.GetRequiredKeyedService<IPrinter>(key);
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

                        await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure,
                            errorMessage: "DIS无法连接,已经重启DIS");
                        this.Logger?.LogWarning("凭条打印失败，原因是DIS服务链接异常,已经重启DIS服务,将再次尝试");
                        break;
                    case EmpTechException exception:
                        var message = LocalizationService?.GetErrorString(exception.ErrorCode) ?? exception.Message;
                        await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure,
                            exception.ErrorCode, message);
                        if (enableManualErrors.Contains(exception.ErrorCode))
                        {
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

    protected override async Task OnLoaded()
    {
        AudioService?.PlayAsync("回执单领取提示");
        if (this.FlowData != null)
        {
            var dto = BuildEntrySlipPrinterDto(this.FlowData);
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
            PhotoBusinessNo = flowData.BusinessNo,
            PicPath = flowData.SelectedPhoto.PhotoPath
        };
    }

    public async Task StartPrinting(EntrySlipPrinterModel dto)
    {
        try
        {
            if (this._printer != null && _compositePipeline != null)
            {
                await _compositePipeline.ExecuteAsync(async token =>
                    {
                        _eventId = await BusinessFlowService!.RecordEventStartAsync(this.PageId, "SlipPrint");
                        await this._printer!.PrintByEclAsync(dto, cancellationToken: token);
                        await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Success);
                    },
                    _cts?.Token ?? CancellationToken.None);
            }

            if (_option!.CurrentValue.PrintTime > 0)
                await Task.Delay(_option!.CurrentValue.PrintTime * 1000);
            //打印成功跳转到完成页面
            this.NavigationService!.NavigateTo<FinishedViewModel>();
        }
        catch (OperationCanceledException)
        {
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Canceled);
            this.Logger?.LogInformation("凭条打印失败，指令被取消,请忽略");
            this.NavigationService!.NavigateTo<ElectronicSlipViewModel>();
        }
        catch (SkipException)
        {
            this.Logger?.LogInformation("凭条打印失败,跳过打印,继续下一步");
            this.NavigationService!.NavigateTo<ElectronicSlipViewModel>();
        }
        catch (EmpTechException ex)
        {
            this.Logger?.LogError(ex, "凭条打印失败");
            var message = this.LocalizationService?.GetErrorString(ex.ErrorCode);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure, ex.ErrorCode, message);
            if (!string.IsNullOrEmpty(message) && this.DialogService != null)
                await this.DialogService.ShowErrorAsync(message);
            this.NavigationService!.NavigateTo<ElectronicSlipViewModel>();
        }
        catch (Exception ex)
        {
            this.Logger?.LogError(ex, "凭条打印失败");
            var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.SystemError);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure, ErrorCodeUnity.SystemError,
                message);
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
            this.NavigationService!.NavigateTo<ElectronicSlipViewModel>();
        }
    }
}