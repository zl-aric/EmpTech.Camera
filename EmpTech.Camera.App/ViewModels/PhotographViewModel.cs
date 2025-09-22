using System;
using System.Globalization;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.PhotoCapture;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotographViewModel : ViewModelBase
{
    private readonly IPhotoCaptureService? _photoCaptureService;
    private readonly ILogger<PhotographViewModel>? _logger;
    private ClientWebSocket? _videoWSClient;

    public PhotographViewModel()
    {
        this.CanNextStep = false;
        this.IsHanding = false;
        this.BodyContent = this;
    }

    public PhotographViewModel(IPhotoCaptureService photoCaptureService,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        ILogger<PhotographViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData)
    {
        this._photoCaptureService = photoCaptureService;
        this._logger = logger;
        this.CanNextStep = false;
        this.IsHanding = false;
        this.BodyContent = this;
    }

    [ObservableProperty] private string videoUrl = "avares://EmpTech.Camera.App/Assets/face_placehoder.png";

    /// <summary>
    /// 提示消息
    /// </summary>
    [ObservableProperty] private string tipText = string.Empty;

    [ObservableProperty] private int countdown = 180;

    [ObservableProperty] private object? bodyContent = null;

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

    [RelayCommand]
    public async Task StartCapture()
    {
        try
        {
            StartCountdown();

            if (this._photoCaptureService != null)
            {
                this.IsHanding = false;
                CanCancel = false;
                _ = await this._photoCaptureService.InitAsync();
                CanCancel = true;
                var video_url = await this._photoCaptureService.OpenAsync();
                var results = this._photoCaptureService.StartCaptureAsync(new StartCaptureParam()
                {
                    PhotoType = this.FlowData!.BusinessType.ToString(),
                    Language = "zh"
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
                                //开始执行
                                break;
                            case "NotifyCaptureReady":
                                //照相设备初始化完成,此时可以开始显示视频流
                                // 不阻塞当前方法
                                _ = Task.Run(async () =>
                                {
                                    await ConnectWebSocketAsync(video_url, content => { VideoUrl = content; });
                                });
                                break;
                            case "NotifyCameraClosed":
                                //相机已关闭,此时隐藏视频流，显示处理中动画
                                if (_videoWSClient != null)
                                    _videoWSClient.Dispose();
                                this.IsHanding = true;
                                break;
                            case "NotifyButtonStatus":
                                //按钮控制,控制中止按钮状态，在初始化过程中和开始拍照后不可用，其余时间可用
                                CanCancel = false;
                                break;
                            case "NotifyMessage":
                                //提示消息,
                                this.TipText = subReponse.Data["msg"].ToString();
                                this.TipImageUrl = subReponse.Data["imgPath"].ToString();
                                break;
                        }
                    }
                    else if (subReponse.IsSuccess)
                    {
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

                        this.NavigationService!.NavigateTo<PhotographSelectViewModel>();
                    }
                    else
                    {
                        //拍照失败
                        throw new EmpTechException($"dis error: {subReponse.Message}",
                            subReponse.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
                    }
                }

                // await this._photoCaptureService.StopCaptureAsync();
            }
        }
        catch (Exception e)
        {
            throw;
        }
    }

    /// <summary>
    /// 连接 WebSocket 并开始接收视频流
    /// </summary>
    /// <param name="url">WebSocket 地址</param>
    /// <param name="onMessageReceived">消息回调</param>
    private async Task ConnectWebSocketAsync(string url, Action<string> onMessageReceived)
    {
        this._logger?.LogDebug("开启视频流线程:{url}", url);
        _videoWSClient = new ClientWebSocket();
        var buffer = new byte[1024 * 1024];
        await _videoWSClient.ConnectAsync(new Uri(url), CancellationToken.None);
        while (_videoWSClient.State == WebSocketState.Open)
        {
            this._logger?.LogDebug("视频流WS已经链接上");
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

    protected override void OnCancel()
    {
        this._photoCaptureService?.StopCaptureAsync().GetAwaiter().GetResult();
    }

    /// <summary>
    /// 倒计时结束，自动调用取消指令
    /// </summary>
    private void StartCountdown()
    {
        var _timer = new DispatcherTimer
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