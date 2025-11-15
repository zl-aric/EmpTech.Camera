using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.DisWebSocket;
using EmpTech.Camera.App.Settings.OCR;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using EmpTech.Core.Exceptions;
using EmpTech.DisOCRReader;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using Polly.Timeout;
using System;
using System.Net.Http;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.Data.Enums;
using EmpTech.DisIOControl;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByScanPassportViewModel : ViewModelBase
{
    private long _eventId;
    private readonly ResiliencePipeline? _compositePipeline;
    private readonly CancellationTokenSource? _cts;

    protected IOptionsMonitor<OCROption>? OCROption { get; private set; }
    protected IOptionsMonitor<TakePhotoOption>? TakePhotoOption { get; private set; }
    protected IIOControl? IIOControl { get; private set; }
    protected IOCRReader? IOCRReader { get; private set; }

    [ObservableProperty] private bool otherAuthTypeEnable;

    public AuthByScanPassportViewModel()
    {
        this.CanNextStep = true;
        this.CanCancel = true;
        this.CanPrevStep = true;
        this.OtherAuthTypeEnable = true;
    }

    public AuthByScanPassportViewModel(IServiceProvider provider)
        : base(provider)
    {
        TakePhotoOption = provider.GetRequiredService<IOptionsMonitor<TakePhotoOption>>();
        OCROption = provider.GetRequiredService<IOptionsMonitor<OCROption>>();

        var ioKey = IOControlConstants.GetServiceKey(this.GeneralOption!.CurrentValue.IOControlRuntime);
        IIOControl = provider.GetRequiredKeyedService<IIOControl>(ioKey);
        var oCRKey = OCRConstants.GetServiceKey(OCROption.CurrentValue.Runtime);
        IOCRReader = provider.GetRequiredKeyedService<IOCRReader>(oCRKey);

        this._cts = new CancellationTokenSource();
        this.CanNextStep = true;
        this._compositePipeline = CreateCompositePipeline();

        if (this.FlowData!.BusinessType == BusinessType.ExitAndEntry)
            this.OtherAuthTypeEnable = false;
    }

    protected override async Task OnLoaded()
    {
        AudioService?.PlayAsync("刷护照提示");
        await LedOperationAsync(true);
        await StartReading();
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
        await StopReading();
        await LedOperationAsync(false);
        if (_cts != null)
            await this._cts.CancelAsync();
    }

    public async Task LedOperationAsync(bool on)
    {
        try
        {
            var ledIndex = OCROption?.CurrentValue.LedIndex;
            if (ledIndex == null) return;
            if (IIOControl == null) return;
            if (on)
                await this.IIOControl.OpenLedAsync([new LedOperationModel() { Index = ledIndex.Value }]);
            else
                await this.IIOControl.CloseLedAsync([new LedOperationModel() { Index = ledIndex.Value }]);
        }
        catch (Exception e)
        {
            this.Logger?.LogWarning("操作Led灯失败,忽略该错误");
        }
    }

    private async Task ReadPassportAsync(CancellationToken token = default)
    {
        if (this.IOCRReader != null)
        {
            this.Logger?.LogInformation("开始执行OCR读取流程");
            _ = await this.IOCRReader.OpenAsync(null, token);

            this.Logger?.LogInformation("打开OCR阅读器成功，开始读取数据");
            var documentInfo = await this.IOCRReader.ReadAsync(null, token);
            if (documentInfo != null)
            {
                this.Logger?.LogInformation("读取证件证信息成功");
                var documentNo = documentInfo["zjhm"].ToString();
                //校验是否可以继续拍照
                if (TakePhotoOption!.CurrentValue.RestrictionEnable)
                {
                    var counts = await TakePhotoRecordService!.GetLastRecordCountAsync(documentNo,
                        TakePhotoOption.CurrentValue.IntervalTime);
                    if (counts >= TakePhotoOption.CurrentValue.TakePhotoTimes)
                    {
                        throw new TakePhotoLimitedException();
                    }
                }

                this.FlowData!.AuthType = AuthType.AuthByScanPassport;
                this.FlowData!.No = documentNo;
                await BusinessFlowService!.UpdateAuthTypeAsync(this.FlowData!.FlowId!.Value,
                    AuthType.AuthByScanPassport);
                this.NavigationService?.NavigateTo<NotificationViewModel>();
            }
            else
            {
                this.Logger?.LogInformation("没有读取到证件信息");
                throw new OCRNoDataException();
            }
        }
    }

    public async Task StartReading()
    {
        try
        {
            await _compositePipeline!.ExecuteAsync(async token =>
                {
                    _eventId = await BusinessFlowService!.RecordEventStartAsync(this.PageId, "ReadPassportAsync");
                    await ReadPassportAsync(token);
                    await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Success);
                },
                _cts?.Token ?? CancellationToken.None);
        }
        catch (OperationCanceledException)
        {
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Canceled);
            this.Logger?.LogInformation("离开页面，OCR阅读器指令被取消,请忽略");
        }
        catch (EmpTechException ex)
        {
            this.Logger?.LogError(ex.ToString());
            var message = this.LocalizationService?.GetErrorString(ex.ErrorCode);
            if (ex is TakePhotoLimitedException or IdCardExpiredException)
            {
                await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Success, ex.ErrorCode, message);
            }
            else
            {
                await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure, ex.ErrorCode, message);
                await BusinessFlowService!.FailFlowAsync(this.FlowData!.FlowId!.Value, ex.ErrorCode, ex.ToString());
            }

            if (!string.IsNullOrEmpty(message))
                await this.DialogService!.ShowErrorAsync(message!);
        }
        catch (Exception ex)
        {
            this.Logger?.LogError(ex.ToString());
            var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.SystemError);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure, ErrorCodeUnity.SystemError,
                message);
            await BusinessFlowService!.FailFlowAsync(this.FlowData!.FlowId!.Value, ErrorCodeUnity.SystemError,
                ex.ToString());
            if (!string.IsNullOrEmpty(message))
                await this.DialogService!.ShowErrorAsync(message!);
        }
    }

    public async Task StopReading()
    {
        try
        {
            if (IOCRReader != null)
            {
                await IOCRReader.StopAsync();
            }
        }
        catch (Exception e)
        {
            this.Logger?.LogError(e, "OCR阅读器停止读取时发生错误,可以忽略");
        }
    }

    private ResiliencePipeline CreateCompositePipeline()
    {
        var builder = new ResiliencePipelineBuilder();
        if (OCROption!.CurrentValue.RetryTimes <= 0) return builder.Build();

        builder.AddRetry(new RetryStrategyOptions //重试2次
        {
            ShouldHandle = new PredicateBuilder()
                .Handle<HttpRequestException>()
                .Handle<WebSocketException>(),
            MaxRetryAttempts = OCROption!.CurrentValue.RetryTimes,
            OnRetry = async (args) =>
            {
                switch (args.Outcome.Exception)
                {
                    case HttpRequestException:
                    case WebSocketException:
                        //重启DIS服务
                        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                        {
                            ProcessHelper.ReStartDisServiceOnLinux(DisWebSocketExtenOption!.CurrentValue.DisAppName);
                            if (DisWebSocketExtenOption.CurrentValue.RestartDelayMs > 0)
                                await Task.Delay(DisWebSocketExtenOption.CurrentValue.RestartDelayMs * 1000);
                        }
                        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                        {
                            ProcessHelper.ReStartDisServiceOnWindows(DisWebSocketExtenOption!.CurrentValue.DisAppName);
                            if (DisWebSocketExtenOption.CurrentValue.RestartDelayMs > 0)
                                await Task.Delay(DisWebSocketExtenOption.CurrentValue.RestartDelayMs * 1000);
                        }

                        this.Logger?.LogWarning("OCR阅读器读取失败，重启DIS服务");
                        break;
                }

                await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure,
                    errorMessage: "DIS无法连接,已经重启DIS");
                this.Logger?.LogWarning("OCR阅读器读取失败，正在进行第 {RetryAttempt} 次重试", args.AttemptNumber + 1);
                await ValueTask.CompletedTask;
            }
        });
        return builder.Build();
    }
}