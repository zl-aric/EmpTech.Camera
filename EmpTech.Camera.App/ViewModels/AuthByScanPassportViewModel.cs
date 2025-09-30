using System;
using System.Net.Http;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Service.OCR;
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

public partial class AuthByScanPassportViewModel : ViewModelBase
{
    private readonly IOCRReader? _ocrReader;
    private readonly ILogger<AuthByScanIdCardViewModel>? _logger;
    private readonly IOptionsMonitor<OCROption>? _option;
    private readonly IOptionsMonitor<DisWebSocketOption>? _disWebSocketOption;
    private readonly IOptionsMonitor<TakePhotoOption>? _takePhotoOption;
    private readonly TakePhotoRecordService? _photoRecordService;
    private readonly IDialogService? _dialogService;
    private readonly ResiliencePipeline? _compositePipeline;

    public AuthByScanPassportViewModel()
    {
        this.CanNextStep = true;
        this.CanCancel = true;
        this.CanPrevStep = true;
    }

    public AuthByScanPassportViewModel(IServiceProvider serviceProvider,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        ILogger<AuthByScanIdCardViewModel> logger,
        IOptionsMonitor<OCROption> option,
        IOptionsMonitor<DisWebSocketOption> disWebSocketOption,
        IOptionsMonitor<TakePhotoOption> takePhotoOption,
        TakePhotoRecordService takePhotoRecordService,
        IDialogService dialogService)
        : base(navigationService, localizationService, audioService, flowData)
    {
        this._photoRecordService = takePhotoRecordService;
        this._takePhotoOption = takePhotoOption;
        this._disWebSocketOption = disWebSocketOption;
        this._option = option;
        this._logger = logger;
        this.CanNextStep = true;
        this._dialogService = dialogService;
        this._compositePipeline = CreateCompositePipeline();

        var key = OCRConstants.MockKey;
        this._ocrReader = serviceProvider.GetRequiredKeyedService<IOCRReader>(key);
    }

    protected override async Task OnAttachedToVisualTree()
    {
        await StartReading();
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        await StopReading();
    }
    
    private async Task ReadPassportAsync(CancellationToken token = default)
    {
        if (this._ocrReader != null)
        {
            _logger?.LogInformation("开始执行OCR读取流程");
            _ = await this._ocrReader.OpenAsync(null, token);

            _logger?.LogInformation("打开OCR阅读器成功，开始读取数据");
            var documentInfo = await this._ocrReader.ReadAsync(null, token);
            if (documentInfo != null)
            {
                _logger?.LogInformation("读取证件证信息成功");
                var documentNo = documentInfo["zjhm"].ToString();
                //校验是否可以继续拍照
                if (_takePhotoOption!.CurrentValue.RestrictionEnable)
                {
                    var counts = await _photoRecordService!.GetLastRecordCountAsync(documentNo,
                        _takePhotoOption.CurrentValue.IntervalTime);
                    if (counts >= _takePhotoOption.CurrentValue.TakePhotoTimes)
                    {
                        throw new TakePhotoLimitedException();
                    }
                }

              
                this.FlowData!.AuthType = AuthType.AuthByScanPassport;
                this.FlowData!.No = documentNo;
                this.NavigationService?.NavigateTo<NotificationViewModel>();
            }
            else
            {
                _logger?.LogInformation("没有读取到证件信息");
                throw new OCRNoDataException();
            }
        }
    }

    public async Task StartReading()
    {
        try
        {
            if (_option!.CurrentValue.Retryable)
            {
                await _compositePipeline!.ExecuteAsync(async token => { await ReadPassportAsync(token); });
            }
            else
            {
                await ReadPassportAsync();
            }
        }
        catch (TaskCanceledException)
        {
            _logger?.LogDebug("OCR阅读器指令被取消,请忽略");
        }
        catch (EmpTechException ex)
        {
            var message = this.LocalizationService?.GetErrorString(ex.ErrorCode);
            await this._dialogService!.ShowErrorAsync(message!);
        }
        catch (Exception)
        {
            var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.SystemError);
            await this._dialogService!.ShowErrorAsync(message!);
        }
    }

    public async Task StopReading()
    {
        try
        {
            if (_ocrReader != null)
            {
                await _ocrReader.StopAsync();
            }
        }
        catch (Exception e)
        {
            this._logger?.LogError(e, "OCR阅读器停止读取时发生错误,可以忽略");
        }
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
                            await Task.Delay(3000);
                            _logger?.LogWarning("OCR阅读器读取失败，重启DIS服务");
                            break;
                        default:
                            break;
                    }

                    _logger?.LogWarning("OCR阅读器读取失败，正在进行第 {RetryAttempt} 次重试", args.AttemptNumber + 1);
                    await ValueTask.CompletedTask;
                }
            })
            .AddTimeout(new TimeoutStrategyOptions() // 每次的超时时间为30秒
            {
                Timeout = TimeSpan.FromSeconds(30),
                OnTimeout = (args) =>
                {
                    _logger?.LogWarning("OCR阅读器读取失败，执行超时");
                    return ValueTask.CompletedTask;
                }
            })
            .Build();
    }
}