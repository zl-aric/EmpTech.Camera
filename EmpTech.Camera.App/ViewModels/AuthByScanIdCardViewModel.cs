using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.DisWebSocket;
using EmpTech.Camera.App.Settings.IdCard;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using EmpTech.Core.Enums;
using EmpTech.Core.Exceptions;
using EmpTech.DisIDCardReader;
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
using Newtonsoft.Json;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByScanIdCardViewModel : ViewModelBase
{
    private long _eventId;
    private const int TimeOut = 220000;
    private readonly ResiliencePipeline? _compositePipeline;
    private readonly CancellationTokenSource? _cts;
    protected IOptionsMonitor<IdCardOption>? IdCardOption { get; private set; }
    protected IOptionsMonitor<TakePhotoOption>? TakePhotoOption { get; private set; }
    protected IIOControl? IIOControl { get; private set; }

    protected IIdCardReader? IIdCardReader { get; private set; }

    [ObservableProperty] private bool otherAuthTypeEnable;

    public AuthByScanIdCardViewModel()
    {
        this.CanNextStep = true;
        this.OtherAuthTypeEnable = true;
    }

    public AuthByScanIdCardViewModel(IServiceProvider provider)
        : base(provider)
    {
        TakePhotoOption = provider.GetRequiredService<IOptionsMonitor<TakePhotoOption>>();
        IdCardOption = provider.GetRequiredService<IOptionsMonitor<IdCardOption>>();

        var ioKey = IOControlConstants.GetServiceKey(this.GeneralOption!.CurrentValue.IOControlRuntime);
        IIOControl = provider.GetRequiredKeyedService<IIOControl>(ioKey);

        var idCardKey = IdCardConstants.GetServiceKey(IdCardOption.CurrentValue.Runtime);
        IIdCardReader = provider.GetRequiredKeyedService<IIdCardReader>(idCardKey);

        this._cts = new CancellationTokenSource();
        this._compositePipeline = CreateCompositePipeline();
        //只有出入境业务时才能使用其他认证方式
        if (this.FlowData!.BusinessType == BusinessType.ExitAndEntry)
            this.OtherAuthTypeEnable = true;
    }

    protected override async Task OnLoaded()
    {
        AudioService?.PlayAsync("刷身份证提示");
        await LedOperationAsync(true);
        await StartReading();
    }

    public async Task LedOperationAsync(bool on)
    {
        try
        {
            var ledIndex = IdCardOption?.CurrentValue.LedIndex;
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

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
        await StopReading();
        await LedOperationAsync(false);
        if (_cts != null)
            await this._cts.CancelAsync();
    }

    private ResiliencePipeline CreateCompositePipeline()
    {
        var builder = new ResiliencePipelineBuilder();
        if (IdCardOption!.CurrentValue.RetryTimes <= 0) return builder.Build();
        builder.AddRetry(new RetryStrategyOptions //重试2次
        {
            ShouldHandle = new PredicateBuilder()
                .Handle<HttpRequestException>()
                .Handle<WebSocketException>(),
            MaxRetryAttempts = IdCardOption!.CurrentValue.RetryTimes,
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

                        this.Logger?.LogWarning("身份证读取失败，原因是DIS服务链接异常,已经重启DIS服务,将再次尝试");
                        break;
                }

                await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure,
                    errorMessage: "DIS无法连接,已经重启DIS");
                this.Logger?.LogWarning("身份证读取失败，正在进行第 {RetryAttempt} 次重试", args.AttemptNumber + 1);
                await ValueTask.CompletedTask;
            }
        });
        return builder.Build();
    }

    private async Task ReadIdCardAsync(CancellationToken token = default)
    {
        if (this.IIdCardReader != null)
        {
            this.Logger?.LogInformation("开始执行身份证读取流程");
            _ = await this.IIdCardReader.OpenAsync(TimeOut, token);
            this.Logger?.LogInformation("打开身份证阅读器成功，开始读取数据");
            var idCardInfo = await this.IIdCardReader.ReadAsync(TimeOut, token);
            await IIdCardReader.CloseAsync(TimeOut, token);
            if (idCardInfo != null)
            {
                this.Logger?.LogInformation("读取身份证信息成功");

                //校验是否可以继续拍照
                if (TakePhotoOption!.CurrentValue.RestrictionEnable)
                {
                    var counts = await TakePhotoRecordService!.GetLastRecordCountAsync(idCardInfo.No,
                        TakePhotoOption.CurrentValue.IntervalTime);
                    if (counts >= TakePhotoOption.CurrentValue.TakePhotoTimes)
                    {
                        throw new TakePhotoLimitedException();
                    }
                }

                var (age, isMan) = EmpTechUnity.Parse(idCardInfo.No);
                if (this.IdCardOption!.CurrentValue.MinAge > 0 && age < this.IdCardOption!.CurrentValue.MinAge)
                {
                    this.Logger?.LogInformation("身份证年龄限制");
                    throw new IdCardAgeLimitedException();
                }

                if (IdCardOption.CurrentValue.ExpiryDateValidated)
                {
                    if (DateTime.Now < idCardInfo.IssueDate ||
                        DateTime.Now > idCardInfo.ExpiryDate)
                    {
                        this.Logger?.LogInformation("身份证有效期检查过期");
                        throw new IdCardExpiredException();
                    }
                }

                this.FlowData!.AuthType = AuthType.AuthByScanIdCard;
                this.FlowData!.No = idCardInfo.No;
                this.FlowData.Name = idCardInfo.Name;
                this.FlowData!.Age = age;
                this.FlowData.Sex = isMan ? SexType.Man : SexType.Women;

                await BusinessFlowService!.UpdateAuthTypeAsync(this.FlowData!.FlowId!.Value, AuthType.AuthByScanIdCard);
                this.NavigationService?.NavigateTo<NotificationViewModel>();
            }
            else
            {
                this.Logger?.LogInformation("没有读取到身份证信息");
                throw new IdCardNoDataException();
            }
        }
    }

    public async Task StartReading()
    {
        try
        {
            await _compositePipeline!.ExecuteAsync(async token =>
                {
                    _eventId = await BusinessFlowService!.RecordEventStartAsync(this.PageId, "ReadIdCardAsync");
                    await ReadIdCardAsync(token);
                    await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Success);
                },
                this._cts?.Token ?? CancellationToken.None);
        }
        catch (OperationCanceledException)
        {
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Canceled);
            this.Logger?.LogInformation("离开页面，身份证阅读器指令被取消,请忽略");
        }
        catch (EmpTechException ex)
        {
            this.Logger?.LogError(ex.ToString());
            var message = this.LocalizationService?.GetErrorString(ex.ErrorCode);
            //这种不记录为流程失败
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
                await this.DialogService?.ShowErrorAsync(message);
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
                await this.DialogService?.ShowErrorAsync(message);
        }
    }

    public async Task StopReading()
    {
        try
        {
            if (IIdCardReader != null)
            {
                await IIdCardReader.StopAsync();
            }
        }
        catch (Exception e)
        {
            this.Logger?.LogWarning(e, "身份证读取器停止读取时发生错误,可以忽略");
        }
    }
}