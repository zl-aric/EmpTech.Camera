using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.DisWebSocket;
using EmpTech.Camera.App.Settings.IdCard;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.Enums;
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
using EmpTech.DisIOControl;
using Newtonsoft.Json;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByScanIdCardViewModel : ViewModelBase
{
    private const int TimeOut = 220000;
    private readonly IIdCardReader? _idCardReader;
    private readonly ResiliencePipeline? _compositePipeline;
    private readonly IOptionsMonitor<IdCardOption>? _option;
    private readonly IOptionsMonitor<DisWebSocketExtenOption>? _disWebSocketOption;
    private readonly IOptionsMonitor<TakePhotoOption>? _takePhotoOption;
    private readonly TakePhotoRecordService? _photoRecordService;
    private readonly IIOControl? _ioControl;
    private CancellationTokenSource? _cts;

    [ObservableProperty] private bool otherAuthTypeEnable;

    public AuthByScanIdCardViewModel()
    {
        this.CanNextStep = true;
        this.OtherAuthTypeEnable = true;
    }

    public AuthByScanIdCardViewModel(IServiceProvider serviceProvider,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        ILogger<AuthByScanIdCardViewModel> logger,
        IOptionsMonitor<GeneralOption> generalOption,
        IOptionsMonitor<IdCardOption> option,
        IOptionsMonitor<DisWebSocketExtenOption> disWebSocketOption,
        IOptionsMonitor<TakePhotoOption> takePhotoOption,
        TakePhotoRecordService takePhotoRecordService,
        IDialogService dialogService)
        : base(generalOption, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        this._cts = new CancellationTokenSource();
        this._photoRecordService = takePhotoRecordService;
        this._takePhotoOption = takePhotoOption;
        this._disWebSocketOption = disWebSocketOption;
        this._option = option;
        this.CanNextStep = true;
        this._compositePipeline = CreateCompositePipeline();

        //只有出入境业务时才能使用其他认证方式
        if (flowData.BusinessType == BusinessType.ExitAndEntry)
            this.OtherAuthTypeEnable = true;

        var ioKey = IOControlConstants.GetServiceKey(generalOption.CurrentValue.IOControlRuntime);
        this._ioControl = serviceProvider.GetRequiredKeyedService<IIOControl>(ioKey);

        var key = IdCardConstants.GetServiceKey(option.CurrentValue.Runtime);
        this._idCardReader = serviceProvider.GetRequiredKeyedService<IIdCardReader>(key);
    }

    protected override async Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("刷身份证提示");
        await LedOperationAsync(true);
        await StartReading();
    }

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
        if (_option!.CurrentValue.RetryTimes <= 0) return builder.Build();
        builder.AddRetry(new RetryStrategyOptions //重试2次
        {
            ShouldHandle = new PredicateBuilder()
                .Handle<HttpRequestException>()
                .Handle<WebSocketException>(),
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

                        this.Logger?.LogWarning("身份证读取失败，原因是DIS服务链接异常,已经重启DIS服务,将再次尝试");
                        break;
                }

                this.Logger?.LogWarning("身份证读取失败，正在进行第 {RetryAttempt} 次重试", args.AttemptNumber + 1);
                await ValueTask.CompletedTask;
            }
        });
        return builder.Build();
    }

    private async Task ReadIdCardAsync(CancellationToken token = default)
    {
        if (this._idCardReader != null)
        {
            this.Logger?.LogInformation("开始执行身份证读取流程");
            _ = await this._idCardReader.OpenAsync(TimeOut, token);

            this.Logger?.LogInformation("打开身份证阅读器成功，开始读取数据");
            var idCardInfo = await this._idCardReader.ReadAsync(TimeOut, token);
            await _idCardReader.CloseAsync(TimeOut, token);
            if (idCardInfo != null)
            {
                this.Logger?.LogInformation("读取身份证信息成功");

                //校验是否可以继续拍照
                if (_takePhotoOption!.CurrentValue.RestrictionEnable)
                {
                    var counts = await _photoRecordService!.GetLastRecordCountAsync(idCardInfo.No,
                        _takePhotoOption.CurrentValue.IntervalTime);
                    if (counts >= _takePhotoOption.CurrentValue.TakePhotoTimes)
                    {
                        throw new TakePhotoLimitedException();
                    }
                }

                var (age, isMan) = EmpTechUnity.Parse(idCardInfo.No);
                if (this._option!.CurrentValue.MinAge > 0 && age < this._option!.CurrentValue.MinAge)
                {
                    this.Logger?.LogInformation("身份证年龄限制");
                    throw new IdCardAgeLimitedException();
                }

                if (_option.CurrentValue.ExpiryDateValidated)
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
            await _compositePipeline!.ExecuteAsync(async token => { await ReadIdCardAsync(token); },
                this._cts?.Token ?? CancellationToken.None);
        }
        catch (OperationCanceledException)
        {
            this.Logger?.LogInformation("离开页面，身份证阅读器指令被取消,请忽略");
        }
        catch (EmpTechException ex)
        {
            this.Logger?.LogError(ex.ToString());
            var message = this.LocalizationService?.GetErrorString(ex.ErrorCode);
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
        }
        catch (Exception ex)
        {
            this.Logger?.LogError(ex.ToString());
            var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.SystemError);
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
        }
    }

    public async Task StopReading()
    {
        try
        {
            if (_idCardReader != null)
            {
                await _idCardReader.StopAsync();
            }
        }
        catch (Exception e)
        {
            this.Logger?.LogWarning(e, "身份证读取器停止读取时发生错误,可以忽略");
        }
    }
}