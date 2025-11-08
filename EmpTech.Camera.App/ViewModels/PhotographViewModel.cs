using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using EmpTech.Core.Exceptions;
using EmpTech.DisPhotoCapture;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Polly;
using Polly.Retry;
using Polly.Timeout;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.App.Settings.ManualCheck;
using EmpTech.Camera.App.Timer;
using EmpTech.Camera.Service.Enums;
using EmpTech.ManualCheck.ChengDu;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotographViewModel : ViewModelBase
{
    private readonly IOptionsMonitor<ManualCheckExtenOption>? _manualCheckOption;
    private readonly IOptionsMonitor<TakePhotoOption>? _option;
    private readonly TakePhotoRecordService? _photoRecordService;
    private readonly IPhotoCaptureService? _photoCaptureService;
    private readonly IManualCheckService? _manualCheckService;
    private ClientWebSocket? _videoWSClient;
    private MessengerCountdownTimer? _timer;
    private readonly ResiliencePipeline? _compositePipeline;
    private CancellationTokenSource? _cts;
    private volatile bool _isNavigated;


    public PhotographViewModel()
    {
        this.CanNextStep = false;
    }

    public PhotographViewModel(IServiceProvider serviceProvider,
        IOptionsMonitor<TakePhotoOption> option,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        TakePhotoRecordService takePhotoRecordService,
        ILogger<PhotographViewModel> logger,
        IOptionsMonitor<ManualCheckExtenOption> manualCheckOption,
        IOptionsMonitor<GeneralOption> generalOption,
        IDialogService dialogService)
        : base(generalOption, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        this._cts = new CancellationTokenSource();
        this._option = option;
        this._photoRecordService = takePhotoRecordService;
        var key = PhotoCaptureConstants.GetServiceKey(option.CurrentValue.Runtime);
        this._photoCaptureService = serviceProvider.GetRequiredKeyedService<IPhotoCaptureService>(key);
        this._manualCheckOption = manualCheckOption;
        var manualCheckKey = ManualCheckConstants.GetServiceKey(manualCheckOption.CurrentValue.Runtime);
        _manualCheckService = serviceProvider.GetRequiredKeyedService<IManualCheckService>(manualCheckKey);
        this.CanNextStep = false;
        this._compositePipeline = CreateCompositePipeline();
    }

    [ObservableProperty] private string videoUrl = "avares://EmpTech.Camera.App/Assets/face_placehoder.png";

    /// <summary>
    /// 提示消息
    /// </summary>
    [ObservableProperty] private string tipText = string.Empty;

    [ObservableProperty] private int countdown = 300;

    /// <summary>
    /// 提示图片
    /// </summary>
    [ObservableProperty] private string tipImageUrl = "avares://EmpTech.Camera.App/Assets/face_placehoder.png";

    [ObservableProperty] private CameraState state = CameraState.Opening;

    [ObservableProperty] private string handingText = string.Empty;
    [ObservableProperty] private string handingSubText = string.Empty;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(TakePhotoCommand))]
    private bool canTakePhoto = false;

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
                                ProcessHelper.RunLinuxShellSync(_option!.CurrentValue.PhotoServerStopPath);
                                ProcessHelper.RunLinuxShellDetached(_option!.CurrentValue.PhotoServerStartPath, "&");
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

                this.Logger?.LogWarning("拍照失败，正在进行第 {RetryAttempt} 次重试", args.AttemptNumber + 1);
                await ValueTask.CompletedTask;
            }
        });
        return builder.Build();
    }

    protected override void OnLocalizationChanged(object sender, CultureInfo culture)
    {
        base.OnLocalizationChanged(sender, culture);
        TipText = GetLocalizedString("Photograph.Tip");
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        _timer?.Stop();
        _timer = null;
        await this._photoCaptureService!.StopCaptureAsync();
        if (_cts != null)
            await this._cts.CancelAsync();
    }

    protected override async Task OnLoaded()
    {
        StartCountdown();
        await StartCapture();
    }

    public async Task StartCapture()
    {
        try
        {
            await _compositePipeline!.ExecuteAsync(async token =>
            {
                if (this._photoCaptureService != null)
                {
                    _ = await this._photoCaptureService.InitAsync(cancellationToken: token);
                    this.Logger?.LogInformation("照相服务初始化完成");
                    var video_url = await this._photoCaptureService.OpenAsync(cancellationToken: token);
                    this.Logger?.LogInformation("照相服务打开完成,发送拍照指令");

                    //母片的类型 CSJOrgPhoto

                    var lang = "zh-CN";
                    if (LocalizationService!.CurrentCulture.Name.StartsWith("en"))
                        lang = "en";

                    var photoType = this.FlowData!.BusinessType switch
                    {
                        BusinessType.DriverLicense => "DriverLicense",
                        BusinessType.ExitAndEntry => "ExitAndEntry",
                        BusinessType.IDCard => "IDCard",
                        BusinessType.SocialInsuranceCard => "SocialInsuranceCard",
                        _ => throw new ArgumentOutOfRangeException()
                    };

                    if (this.FlowData.BusinessType == BusinessType.ExitAndEntry &&
                        _option.CurrentValue.PhotoBackgroundIsBlue)
                    {
                        photoType = "ExitAndEntry_Blue";
                    }

                    if (this.FlowData.BusinessType == BusinessType.ExitAndEntry)
                        photoType += ",CSJOrgPhoto";
                    var results = this._photoCaptureService.StartCaptureAsync(new StartCaptureParam()
                    {
                        PhotoType = photoType,
                        Language = lang
                    }, 1800000, token);
                    await foreach (var subReponse in results)
                    {
                        if (!subReponse.IsFinished)
                        {
                            //trace 消息处理
                            var responseType = subReponse.Data["type"].ToString();
                            switch (responseType)
                            {
                                case PhotoCaptureConstants.NotifyStartFinished:
                                    this.Logger?.LogInformation("照相服务响应：NotifyStartFinished");
                                    //开始执行
                                    break;

                                case PhotoCaptureConstants.NotifyCaptureReady:
                                    this.Logger?.LogInformation("照相服务响应：NotifyCaptureReady");
                                    //照相设备初始化完成,此时可以开始显示视频流
                                    // 不阻塞当前方法
                                    _ = Task.Run(async () =>
                                    {
                                        this.Logger?.LogInformation("准备开启视频流");
                                        await ConnectWebSocketAsync(video_url,
                                            content => { EmpTechUnity.RunOnUIThread(() => { VideoUrl = content; }); });
                                    }, token);
                                    break;

                                case PhotoCaptureConstants.NotifyCameraClosed:
                                    //相机已关闭,此时隐藏视频流，显示处理中动画
                                    this.Logger?.LogInformation("照相服务响应：NotifyCameraClosed");
                                    _videoWSClient?.Dispose();
                                    EmpTechUnity.RunOnUIThread(() => { CanTakePhoto = false; });
                                    MockPhotoHangding();
                                    break;

                                case PhotoCaptureConstants.NotifyButtonStatus:
                                    this.Logger?.LogInformation("照相服务响应：NotifyButtonStatus");
                                    break;

                                case PhotoCaptureConstants.NotifyMessage:
                                    //提示消息,
                                    this.Logger?.LogInformation("照相服务响应：NotifyMessage");
                                    EmpTechUnity.RunOnUIThread(() =>
                                    {
                                        this.TipText = subReponse.Data["msg"].ToString();
                                        this.TipImageUrl = subReponse.Data["imgPath"].ToString();
                                    });
                                    break;
                            }
                        }
                        else if (subReponse.IsSuccess)
                        {
                            if (_isNavigated)
                                return;
                            _isNavigated = true;
                            _timer?.Stop();
                            this.Logger?.LogInformation("拍照成功,进入下一步");
                            //拍照成功,进入下一步
                            EmpTechUnity.RunOnUIThread(() => { CanCancel = false; });
                            FlowData.Photos = [];
                            List<PhotoItem> tempPhotos = [];
                            if (subReponse.Data["photos"] is JArray photos)
                            {
                                foreach (var photo in photos)
                                {
                                    var photoItem = new PhotoItem
                                    {
                                        NotValidatedReason = photo["nopassReason"].ToString(),
                                        OriginalPath = photo["photoPath_Org"].ToString(),
                                        Validated = bool.Parse(photo["passed"].ToString())
                                    };

                                    //只有出入境才有母片
                                    if (this.FlowData!.BusinessType == BusinessType.ExitAndEntry)
                                        photoItem.MasterPhotoPath =
                                            photo["otherCropPhotos"]![0]!["photoPath"].ToString();

                                    //2025-10-30 裁切图失败时，显示原图。但是原图有被强制通过，上传到航信接口的风险，但是原图没有打标，上传预计会失败
                                    var photoPath = photo["photoPath"].ToString();
                                    photoItem.PhotoPath = !string.IsNullOrEmpty(photoPath)
                                        ? photoPath
                                        : photoItem.OriginalPath;
                                    photoItem.PhotoPathExists = !string.IsNullOrEmpty(photoPath);
                                    tempPhotos.Add(photoItem);
                                }
                            }

                            //进行人检
                            if (this._manualCheckOption!.CurrentValue.Enabled)
                            {
                                //先进行人检，将人检后的照片存储在本地
                                //只将我们检测通过的照片进行人检;
                                foreach (var photo in tempPhotos)
                                {
                                    if (!photo.Validated) continue;
                                    if (!File.Exists(photo.PhotoPath)) continue;
                                    var filename = Path.GetFileName(photo.PhotoPath);
                                    var imageBytes = await File.ReadAllBytesAsync(photo.PhotoPath, token);
                                    var imageBase64Str = Convert.ToBase64String(imageBytes);
                                    var args = new UploadParameters
                                    {
                                        FileBaseInfo = imageBase64Str,
                                        FileName = filename,
                                        Sfzhm = FlowData.No
                                    };
                                    var result = await _manualCheckService!.UploadPhotoForCheckAsync(args);
                                    if (result.Success)
                                    {
                                        //将文件保存到本地
                                        var newPath = EmpTechUnity.SaveBase64Image(result.Content,
                                            this._manualCheckOption!.CurrentValue.StoragePath, result.FileId);
                                        photo.PhotoPath = newPath;
                                    }
                                    else
                                    {
                                        var reason =
                                            this.LocalizationService!.GetErrorString("ManualCheckFailed");
                                        photo.NotValidatedReason = reason;
                                        photo.Validated = false;
                                    }
                                }
                            }

                            FlowData.Photos = tempPhotos;
                            //添加一个拍照成功的记录
                            if (FlowData is { Photos: not null } && FlowData.Photos.Any(r => r.Validated))
                            {
                                this.Logger?.LogInformation("拍照成功,添加拍照记录");
                                await this._photoRecordService?.AddAsync(FlowData.No)!;
                            }

                            this.NavigationService!.NavigateTo<PhotographSelectViewModel>();
                        }
                        else
                        {
                            var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.TakePhotoFailed);
                            await this.DialogService?.ShowErrorAsync(message);
                        }
                    }
                }
            }, this._cts?.Token ?? CancellationToken.None);
        }
        catch (OperationCanceledException)
        {
            this.Logger?.LogDebug("离开页面，拍照被取消,请忽略");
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

    private async Task MockPhotoHangding()
    {
        this.State = CameraState.Closed;
        var text = LocalizationService?.GetString("Photograph.PhotoHanding");
        var stageTips = new[]
        {
            LocalizationService?.GetString("Photograph.PhotoHandingTip1"),
            LocalizationService?.GetString("Photograph.PhotoHandingTip2"),
            LocalizationService?.GetString("Photograph.PhotoHandingTip3"),
            LocalizationService?.GetString("Photograph.PhotoHandingTip4"),
            LocalizationService?.GetString("Photograph.PhotoHandingTip5")
        };
        // 假设你绑定了 UI 上的进度百分比属性
        var progress = 0;
        while (progress < 100)
        {
            var stageIndex = Math.Min(progress / 20, stageTips.Length - 1);
            var stageText = stageTips[stageIndex];
            EmpTechUnity.RunOnUIThread(() =>
            {
                this.HandingText = $"{text}    {progress}%";
                this.HandingSubText = stageText;
            });
            progress += 1;

            if (this._manualCheckOption!.CurrentValue.Enabled)
                await Task.Delay(200); // 控制速度 (约 20秒完成)
            else
                await Task.Delay(100); // 控制速度 (约 10秒完成)
        }

        this.HandingText = LocalizationService?.GetString("Photograph.PhotoHandingDone");
    }

    /// <summary>
    /// 连接 WebSocket 并开始接收视频流
    /// </summary>
    /// <param name="url">WebSocket 地址</param>
    /// <param name="onMessageReceived">消息回调</param>
    private async Task ConnectWebSocketAsync(string url, Action<string> onMessageReceived)
    {
        _videoWSClient = new ClientWebSocket();
        var buffer = new byte[1024 * 1024];
        await _videoWSClient.ConnectAsync(new Uri(url), CancellationToken.None);
        while (_videoWSClient.State == WebSocketState.Open)
        {
            using var memoryStream = new MemoryStream();
            WebSocketReceiveResult result;
            do
            {
                result = await _videoWSClient.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await _videoWSClient.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Closed by server",
                        CancellationToken.None);
                    return;
                }

                memoryStream.Write(buffer, 0, result.Count);
            } while (!result.EndOfMessage);

            var message = Encoding.UTF8.GetString(memoryStream.ToArray());
            var videoItem = JsonConvert.DeserializeObject<JObject>(message);
            if (videoItem["code"].ToString() == "0")
            {
                onMessageReceived?.Invoke(videoItem["VideoFrame"].ToString());
                //已经接受到视频流
                if (this.State == CameraState.Opening)
                {
                    EmpTechUnity.RunOnUIThread(() =>
                    {
                        this.State = CameraState.Opened;
                        this.CanTakePhoto = true;
                    });
                }
            }
        }
    }

    [RelayCommand(CanExecute = (nameof(CanTakePhoto)))]
    public async Task TakePhoto()
    {
        SyncActivityContext();
        this.Logger?.LogInformation("手动抓拍");
        if (this._photoCaptureService != null)
            await this._photoCaptureService.TakePhotoAsync(
                cancellationToken: this._cts?.Token ?? CancellationToken.None);
    }

    /// <summary>
    /// 倒计时结束，自动调用取消指令
    /// </summary>
    private void StartCountdown()
    {
        _timer = new MessengerCountdownTimer(this.Countdown);
        _timer.Tick += (_, remaining) => { EmpTechUnity.RunOnUIThread(() => { this.Countdown = remaining; }); };
        _timer.Expired += (_, _) =>
        {
            if (_isNavigated)
                return;
            _isNavigated = true;
            AutoCancelCommand?.Execute(null);
        };
        _timer.Start();
    }
}