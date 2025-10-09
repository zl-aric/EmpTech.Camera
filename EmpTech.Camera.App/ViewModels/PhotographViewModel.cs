using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Settings.Print;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Service.PhotoCapture;
using EmpTech.Camera.Service.Printer;
using EmpTech.Camera.Service.Printer.EntrySlip;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Polly;
using Polly.Retry;
using Polly.Timeout;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotographViewModel : ViewModelBase
{
    private readonly IOptionsMonitor<TakePhotoOption>? _option;
    private readonly TakePhotoRecordService? _photoRecordService;
    private readonly IPhotoCaptureService? _photoCaptureService;
    private readonly ILogger<PhotographViewModel>? _logger;
    private ClientWebSocket? _videoWSClient;
    private IDialogService? _dialogService;
    private DispatcherTimer? _timer;

    public PhotographViewModel()
    {
        this.CanNextStep = false;
        this.IsHanding = false;
    }

    public PhotographViewModel(IServiceProvider serviceProvider,
        IOptionsMonitor<TakePhotoOption> option,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        IDialogService dialogService,
        TakePhotoRecordService takePhotoRecordService,
        ILogger<PhotographViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData)
    {
        this._option = option;
        this._photoRecordService = takePhotoRecordService;
        var key = PhotoCaptureConstants.GetServiceKey(option.CurrentValue.Runtime);
        this._photoCaptureService = serviceProvider.GetRequiredKeyedService<IPhotoCaptureService>(key);
        this._logger = logger;
        this.CanNextStep = false;
        this.IsHanding = false;
        this._dialogService = dialogService;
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

    /// <summary>
    /// 处理中
    /// </summary>
    [ObservableProperty] private bool isHanding = false;

    protected override void OnLocalizationChanged(object sender, CultureInfo culture)
    {
        base.OnLocalizationChanged(sender, culture);
        TipText = GetLocalizedString("Photograph.Tip");
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        _timer?.Stop();
        _timer = null;
        // await this._photoCaptureService!.StopCaptureAsync();
    }

    protected override async Task OnAttachedToVisualTree()
    {
        StartCountdown();
        _logger?.LogInformation("倒计时已经开启");
        await StartCapture();
    }

    public async Task StartCapture()
    {
        if (this._photoCaptureService != null)
        {
            this.IsHanding = false;
            CanCancel = false;
            _ = await this._photoCaptureService.InitAsync();
            _logger?.LogInformation("照相服务初始化完成");
            CanCancel = true;
            var video_url = await this._photoCaptureService.OpenAsync();
            _logger?.LogInformation("照相服务打开完成,发送拍照指令");
            var results = this._photoCaptureService.StartCaptureAsync(new StartCaptureParam()
            {
                PhotoType = this.FlowData!.BusinessType.ToString(),
                Language = "zh-CN"
            }, 1800000);
            await foreach (var subReponse in results)
            {
                if (!subReponse.IsFinished)
                {
                    //trace 消息处理
                    var responseType = subReponse.Data["type"].ToString();
                    switch (responseType)
                    {
                        case "NotifyStartFinished":
                            _logger?.LogInformation("照相服务响应：NotifyStartFinished");
                            //开始执行
                            break;
                        case "NotifyCaptureReady":
                            _logger?.LogInformation("照相服务响应：NotifyCaptureReady");
                            //照相设备初始化完成,此时可以开始显示视频流
                            // 不阻塞当前方法
                            _ = Task.Run(async () =>
                            {
                                _logger?.LogInformation("准备开启视频流");
                                await ConnectWebSocketAsync(video_url, content => { VideoUrl = content; });
                            });
                            break;
                        case "NotifyCameraClosed":
                            //相机已关闭,此时隐藏视频流，显示处理中动画
                            _logger?.LogInformation("照相服务响应：NotifyCameraClosed");
                            _videoWSClient?.Dispose();
                            this.IsHanding = true;
                            break;
                        case "NotifyButtonStatus":
                            _logger?.LogInformation("照相服务响应：NotifyButtonStatus");
                            //按钮控制,控制中止按钮状态，在初始化过程中和开始拍照后不可用，其余时间可用
                            CanCancel = false;
                            break;
                        case "NotifyMessage":
                            //提示消息,
                            _logger?.LogInformation("照相服务响应：NotifyMessage");
                            this.TipText = subReponse.Data["msg"].ToString();
                            this.TipImageUrl = subReponse.Data["imgPath"].ToString();
                            break;
                    }
                }
                else if (subReponse.IsSuccess)
                {
                    _logger?.LogInformation("拍照成功,进入下一步");
                    //拍照成功,进入下一步
                    CanCancel = true;
                    FlowData.Photos = [];
                    if (subReponse.Data["photos"] is JArray photos)
                    {
                        foreach (var photo in photos)
                        {
                            var photoItem = new PhotoItem
                            {
                                NotValidatedReason = photo["nopassReason"].ToString(),
                                OriginalPath = photo["photoPath_Org"].ToString(),
                                PhotoPath = photo["photoPath"].ToString(),
                                Validated = bool.Parse(photo["passed"].ToString())
                            };
                            FlowData.Photos.Add(photoItem);
                        }
                    }

                    //添加一个拍照成功的记录
                    if (FlowData is { Photos: not null } && FlowData.Photos.Any(r => r.Validated))
                    {
                        _logger?.LogInformation("拍照成功,添加拍照记录");
                        await this._photoRecordService?.AddAsync(FlowData.No)!;
                    }

                    this.NavigationService!.NavigateTo<PhotographSelectViewModel>();
                }
                else
                {
                    await this._dialogService?.ShowErrorAsync("系统异常,请联系管理员");
                }
            }
        }
    }

    /// <summary>
    /// 连接 WebSocket 并开始接收视频流
    /// </summary>
    /// <param name="url">WebSocket 地址</param>
    /// <param name="onMessageReceived">消息回调</param>
    private async Task ConnectWebSocketAsync(string url, Action<string> onMessageReceived)
    {
        this._logger?.LogInformation("开启视频流线程:{url}", url);
        _videoWSClient = new ClientWebSocket();
        var buffer = new byte[1024 * 1024];
        await _videoWSClient.ConnectAsync(new Uri(url), CancellationToken.None);
        while (_videoWSClient.State == WebSocketState.Open)
        {
            this._logger?.LogInformation("视频流WS已经链接上");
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
            this._logger?.LogDebug("接收到视频流帧：{message}", message);
            var videoItem = JsonConvert.DeserializeObject<JObject>(message);
            if (videoItem["code"].ToString() == "0")
            {
                onMessageReceived?.Invoke(videoItem["VideoFrame"].ToString());
            }
        }
    }

    [RelayCommand]
    public async Task TakePhoto()
    {
        if (this._photoCaptureService != null)
            await this._photoCaptureService.TakePhotoAsync();
    }


    /// <summary>
    /// 倒计时结束，自动调用取消指令
    /// </summary>
    private void StartCountdown()
    {
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += (s, e) =>
        {
            if (this.Countdown > 0)
            {
                this.Countdown--;
            }
            else
            {
                _timer?.Stop();
                CancelCommand?.Execute(null);
            }
        };
        _timer.Start();
    }
}