using System;
using System.Net.Http;
using System.Net.WebSockets;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.GlobalException;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.IDCard;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByScanIdCardViewModel : ViewModelBase
{
    private readonly IIdCardReader? _idCardReader;
    private readonly ILogger<AuthByScanIdCardViewModel>? _logger;
    private readonly IEnhancedExceptionHandlingService? _enhancedExceptionHandlingService;
    private readonly ResiliencePipeline _compositePipeline;

    public AuthByScanIdCardViewModel()
    {
        this.CanNextStep = true;
    }

    public AuthByScanIdCardViewModel(IIdCardReader idCardReader,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        ILogger<AuthByScanIdCardViewModel> logger,
        IEnhancedExceptionHandlingService enhancedExceptionHandlingService)
        : base(navigationService, localizationService, audioService, flowData)
    {
        this._idCardReader = idCardReader;
        this._logger = logger;
        this.CanNextStep = true;
        this._enhancedExceptionHandlingService = enhancedExceptionHandlingService;
        this._compositePipeline = CreateCompositePipeline();
    }

    private ResiliencePipeline CreateCompositePipeline()
    {
        return new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions //重试2次
            {
                ShouldHandle = new PredicateBuilder()
                    .Handle<HttpRequestException>()
                    .Handle<WebSocketException>()
                    .Handle<DisWebSocketTimeOutException>()
                    .Handle<EmpTechException>()
                    .Handle<TimeoutRejectedException>(),
                MaxRetryAttempts = 2,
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
                            ProcessHelper.ReStartProcess(@"D:\EmpDIS_ToZhangLong\bin\EmpDIS.exe");
                            await Task.Delay(3000);
                            _logger?.LogWarning("身份证读取流程失败，重启DIS服务");
                            break;
                        default:
                            break;
                    }

                    _logger?.LogWarning("身份证读取流程失败，正在进行第 {RetryAttempt} 次重试", args.AttemptNumber + 1);
                    await ValueTask.CompletedTask;
                }
            })
            .AddTimeout(new TimeoutStrategyOptions() // 每次的超时时间为30秒
            {
                Timeout = TimeSpan.FromSeconds(30),
                OnTimeout = (args) =>
                {
                    _logger?.LogWarning("执行超时");
                    return ValueTask.CompletedTask;
                }
            })
            .Build();
    }

    [RelayCommand]
    public async Task StartReading()
    {
        try
        {
            await _compositePipeline.ExecuteAsync(async token =>
            {
                if (this._idCardReader != null)
                {
                    _logger?.LogInformation("开始执行身份证读取流程");
                    _ = await this._idCardReader.OpenAsync(null, token);
          
                    _logger?.LogInformation("打开身份证阅读器成功，开始读取数据");
                    var idCardInfo = await this._idCardReader.ReadAsync(null, token);
                    await _idCardReader.CloseAsync(null, token);
                    if (idCardInfo != null)
                    {
                        this.FlowData!.AuthType = AuthType.AuthByScanIdCard;
                        this.FlowData!.No = idCardInfo.No;
                        this.FlowData.Name = idCardInfo.Name;
                        var (age, isMan) = EmpTechUnity.Parse(idCardInfo.No);
                        this.FlowData!.Age = age;
                        this.FlowData.Sex = isMan ? SexType.Man : SexType.Women;
                        this.NavigationService?.NavigateTo<NotificationViewModel>();
                    }
                    else
                    {
                        throw new EmpTechException("读取身份证数据为空", ErrorCodeUnity.IdCardReadFailed);
                    }
                }
            });
        }
        catch (Exception e)
        {
            this._logger?.LogError("最终处理失败");
            await this._enhancedExceptionHandlingService?.HandleExceptionAsync(e);
        }
    }

    [RelayCommand]
    public async Task StopReading()
    {
        try
        {
            if (this._idCardReader != null)
            {
                await _idCardReader.StopAsync();
            }
        }
        catch (Exception e)
        {
            this._logger?.LogError(e, "停止读取时发生错误,可以忽略");
        }
    }
}