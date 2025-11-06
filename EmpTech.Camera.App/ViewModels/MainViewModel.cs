using System;
using System.Net.Http;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.LicenseVerification;
using EmpTech.Camera.App.Dialogs;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Settings.DisWebSocket;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Utils;
using EmpTech.Core.Exceptions;
using EmpTech.DisPhotoCapture;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using Polly.Timeout;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ILicenseValidator? _licenseValidator;
    private readonly IOptionsMonitor<DisWebSocketExtenOption>? _disWebSocketOption;
    private readonly ResiliencePipeline? _compositePipeline;
    private readonly IOptionsMonitor<TakePhotoOption>? _takePhotoOption;
    private readonly IPhotoCaptureService? _photoCaptureService;

    public MainViewModel()
    {
    }

    public MainViewModel(
        IOptionsMonitor<DisWebSocketExtenOption> disWebSocketOption,
        IOptionsMonitor<GeneralOption> generalOption,
        IOptionsMonitor<TakePhotoOption> takePhotoOption,
        IPhotoCaptureService photoCaptureService,
        INavigationService navigationService,
        ILocalizationService localizationService,
        ILicenseValidator licenseValidator,
        IDialogService dialogService,
        ILogger<MainViewModel> logger)
        : base(option: generalOption, navigationService: navigationService, localizationService: localizationService,
            dialogService: dialogService, logger: logger)
    {
        this._licenseValidator = licenseValidator;
        this._disWebSocketOption = disWebSocketOption;
        this._takePhotoOption = takePhotoOption;
        this._photoCaptureService = photoCaptureService;
        this._compositePipeline = CreateCompositePipeline();
    }

    private ResiliencePipeline CreateCompositePipeline()
    {
        var builder = new ResiliencePipelineBuilder();
        builder.AddRetry(new RetryStrategyOptions
        {
            ShouldHandle = new PredicateBuilder()
                .Handle<HttpRequestException>()
                .Handle<WebSocketException>()
                .Handle<EmpTechException>()
                .Handle<TimeoutRejectedException>(),
            MaxRetryAttempts = 5, //重试5次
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
                    case EmpTechException:
                        //只有第一次重启照相服务，后续只会等待
                        if (args.AttemptNumber == 0)
                        {
                            //重启照相服务 只有Linux下才重启，Windonws 不知道是啥
                            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                            {
                                ProcessHelper.RunLinuxShellSync(_takePhotoOption!.CurrentValue.PhotoServerStopPath);
                                ProcessHelper.RunLinuxShellDetached(_takePhotoOption!.CurrentValue.PhotoServerStartPath,
                                    "&");
                                await Task.Delay(2000);
                                this.Logger?.LogInformation("已经重新照相服务完成，并等待2秒");
                            }
                        }
                        else
                        {
                            await Task.Delay(2000);
                            this.Logger?.LogInformation("未重启照相等待2秒");
                        }

                        break;
                }

                this.Logger?.LogWarning("照相服务初始化失败，正在进行第 {RetryAttempt} 次重试", args.AttemptNumber + 1);
                await ValueTask.CompletedTask;
            }
        });
        return builder.Build();
    }

    [RelayCommand]
    public async Task Loaded()
    {
        SyncActivityContext();

        var validateResult = await ValidateLicenseAsync();
        if (!validateResult)
            return;

        await MakeSureDISServerAsync();

        var initResult = await MakeSureCameraInitAsync();


        GoHome();
    }

    private async Task<bool> ValidateLicenseAsync()
    {
        //授权文件校验
        this.Logger?.LogInformation("开始验证许可证");
        if (_licenseValidator == null)
        {
            this.Logger?.LogInformation("验证器为空,跳过");
            return true;
        }

        var validateLicenseResult = _licenseValidator.ValidateLicenseFile();
        if (validateLicenseResult)
        {
            this.Logger?.LogInformation("许可证验证成功");
            return true;
        }

        var message = LocalizationService!.GetErrorString("ValidateLicenseFailed");
        await this.DialogService!.ShowErrorAsync(message);
        this.Logger?.LogInformation("许可证验证失败");
        return false;
    }

    private async Task MakeSureDISServerAsync()
    {
        //检查DIS是否已经启动，如果没有启动先启动DIS
        var disEnable = ProcessHelper.CheckDIS();
        this.Logger?.LogInformation($"开始检查DIS服务是否已经启动：{disEnable}");
        if (!disEnable)
        {
            //重启DIS服务
            this.Logger?.LogInformation($"正在重启DIS服务");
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

            this.Logger?.LogInformation($"DIS服务以前启动成功");
        }
    }

    private async Task<bool> MakeSureCameraInitAsync()
    {
        try
        {
            var result = await _compositePipeline!.ExecuteAsync(async token =>
                await this._photoCaptureService!.InitAsync(cancellationToken: token));
            return result;
        }
        catch (OperationCanceledException)
        {
            this.Logger?.LogDebug("相机初始化被取消,请忽略");
            return false;
        }
        catch (EmpTechException ex)
        {
            this.Logger?.LogError(ex.ToString());
            var message = this.LocalizationService?.GetErrorString(ex.ErrorCode);
            if (!string.IsNullOrEmpty(message) && this.DialogService != null)
                await this.DialogService.ShowErrorAsync(message);
            return false;
        }
        catch (Exception ex)
        {
            this.Logger?.LogError(ex.ToString());
            var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.SystemError);
            if (!string.IsNullOrEmpty(message) && this.DialogService != null)
                await this.DialogService.ShowErrorAsync(message);
            return false;
        }
    }
}