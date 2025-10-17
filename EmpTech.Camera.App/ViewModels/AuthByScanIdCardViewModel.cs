using System;
using System.Net.Http;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.IDCard;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using Polly.Timeout;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByScanIdCardViewModel : ViewModelBase
{
    private readonly IIdCardReader? _idCardReader;
    private readonly ResiliencePipeline? _compositePipeline;
    private readonly IOptionsMonitor<IdCardOption>? _option;
    private readonly IOptionsMonitor<DisWebSocketOption>? _disWebSocketOption;
    private readonly IOptionsMonitor<TakePhotoOption>? _takePhotoOption;
    private readonly TakePhotoRecordService? _photoRecordService;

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
        IOptionsMonitor<IdCardOption> option,
        IOptionsMonitor<DisWebSocketOption> disWebSocketOption,
        IOptionsMonitor<TakePhotoOption> takePhotoOption,
        TakePhotoRecordService takePhotoRecordService,
        IDialogService dialogService)
        : base(navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        this._photoRecordService = takePhotoRecordService;
        this._takePhotoOption = takePhotoOption;
        this._disWebSocketOption = disWebSocketOption;
        this._option = option;
        this.CanNextStep = true;
        this._compositePipeline = CreateCompositePipeline();

        //只有出入境业务时才能使用其他认证方式
        if (flowData.BusinessType == BusinessType.ExitAndEntry)
            this.OtherAuthTypeEnable = true;

        var key = IdCardConstants.GetServiceKey(option.CurrentValue.Runtime);
        this._idCardReader = serviceProvider.GetRequiredKeyedService<IIdCardReader>(key);
    }

    protected override async Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("刷身份证提示");
        await StartReading();
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
        await StopReading();
    }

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
                            this.Logger?.LogWarning("身份证读取失败，重启DIS服务");
                            break;
                        default:
                            break;
                    }

                    this.Logger?.LogWarning("身份证读取失败，正在进行第 {RetryAttempt} 次重试", args.AttemptNumber + 1);
                    await ValueTask.CompletedTask;
                }
            })
            .AddTimeout(new TimeoutStrategyOptions() // 每次的超时时间为30秒
            {
                Timeout = TimeSpan.FromSeconds(30),
                OnTimeout = (args) =>
                {
                    this.Logger?.LogWarning("身份证读取失败，执行超时");
                    return ValueTask.CompletedTask;
                }
            })
            .Build();
    }

    private async Task ReadIdCardAsync(CancellationToken token = default)
    {
        if (this._idCardReader != null)
        {
            this.Logger?.LogInformation("开始执行身份证读取流程");
            _ = await this._idCardReader.OpenAsync(null, token);

            this.Logger?.LogInformation("打开身份证阅读器成功，开始读取数据");
            var idCardInfo = await this._idCardReader.ReadAsync(null, token);
            await _idCardReader.CloseAsync(null, token);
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
                if (age < this._option!.CurrentValue.MinAge)
                {
                    this.Logger?.LogInformation("身份证年龄限制");
                    throw new IdCardAgeLimitedException();
                }

                if (_option.CurrentValue.ExpiryDateValidated)
                {
                    if (idCardInfo.BeginExpireData.HasValue && DateTime.Now < idCardInfo.BeginExpireData.Value ||
                        idCardInfo.EndExpireData.HasValue && DateTime.Now > idCardInfo.EndExpireData.Value)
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
            if (_option!.CurrentValue.Retryable)
            {
                await _compositePipeline.ExecuteAsync(async token => { await ReadIdCardAsync(token); });
            }
            else
            {
                await ReadIdCardAsync();
            }
        }
        catch (TaskCanceledException)
        {
            this.Logger?.LogDebug("身份证阅读器指令被取消,请忽略");
        }
        catch (EmpTechException ex)
        {
            var message = this.LocalizationService?.GetErrorString(ex.ErrorCode);
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
        }
        catch (Exception)
        {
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