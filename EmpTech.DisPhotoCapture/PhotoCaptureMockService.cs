using EmpTech.DisService;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Concurrent;
using System.Net;
using System.Net.WebSockets;
using System.Text;

namespace EmpTech.DisPhotoCapture;

public class PhotoCaptureMockService : IPhotoCaptureService, IDisposable
{
    // Mock服务专用常量
    private const int MockDelayMs = 100;
    private const int VideoStreamFrameCount = 100;
    private const int ProcessingDelayMs = 5000;
    private const int MessageIntervalFrames = 9;
    private const string DefaultTestImageName = "testphoto.jpg";
    private const string MockVideoStreamUrl = "http://localhost:5000/ws/";

    private readonly ILogger<PhotoCaptureMockService> _logger;
    private HttpListener? _httpListener;
    private readonly ConcurrentBag<WebSocket> _clients = [];
    private bool _disposed;

    public PhotoCaptureMockService(ILogger<PhotoCaptureMockService> logger)
    {
        _logger = logger;
    }

    private string BuildSeq(string cmd)
    {
        return $"{PhotoCaptureConstants.DeviceName}_{cmd}_{DateTime.Now.Ticks}";
    }

    public bool HasInit { get; set; }

    public async Task<bool> InitAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        if (this.HasInit) return true;
        ObjectDisposedException.ThrowIf(_disposed, this);
        _logger.LogDebug("InitAsync executed");
        await Task.Delay(MockDelayMs, cancellationToken);
        this.HasInit = true;
        return true;
    }

    public async Task<string> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _logger.LogDebug("OpenAsync executed");

        await CleanupWebSocketResourcesAsync();

        _httpListener = new HttpListener();
        const string url = MockVideoStreamUrl;
        _httpListener.Prefixes.Add(url);
        _httpListener.Start();

        _ = Task.Run(async () =>
        {
            while (_httpListener.IsListening)
            {
                var ctx = await _httpListener.GetContextAsync();
                if (ctx.Request.IsWebSocketRequest)
                {
                    var wsContext = await ctx.AcceptWebSocketAsync(null);

                    _clients.Add(wsContext.WebSocket);

                    _logger.LogDebug("New WebSocket client connected");
                }
                else
                {
                    ctx.Response.StatusCode = 400;
                    ctx.Response.Close();
                }
            }
        });
        // WebSocket 实际访问地址 (http -> ws)
        return await Task.FromResult("ws://localhost:5000/ws/");
    }

    private string ReadTestImage()
    {
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DefaultTestImageName);

        if (!File.Exists(path))
        {
            _logger.LogWarning("Test image not found at {Path}, using placeholder", path);
            // 返回一个简单的占位符
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("placeholder_image"));
        }

        byte[] imageBytes = File.ReadAllBytes(path);
        return Convert.ToBase64String(imageBytes);
    }

    /// <summary>
    /// 创建响应模型的辅助方法
    /// </summary>
    private DisResponseModel CreateResponse(string seq, string code, JObject data, int? timeout = null)
    {
        return new DisResponseModel()
        {
            Cmd = PhotoCaptureConstants.StartCaptureCmd,
            Code = code,
            Datetime = DateTime.Now.ToString("yyyyMMddHHmmss"),
            Posidx = "00",
            Seq = seq,
            Timeout = timeout?.ToString() ?? DisWebSocketConstants.DisWebSocketOutTime.ToString(),
            Data = data
        };
    }

    public async IAsyncEnumerable<DisResponseModel> StartCaptureAsync(StartCaptureParam startCaptureParam,
        int? timeout = null, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _logger.LogDebug("StartCaptureAsync executed");
        var seq = BuildSeq(PhotoCaptureConstants.StartCaptureCmd);

        // 模拟返回数据（开始执行）
        await Task.Delay(MockDelayMs, cancellationToken);
        yield return CreateResponse(seq, DisResponseCode.Processing, new JObject()
        {
            ["type"] = PhotoCaptureConstants.NotifyStartFinished
        }, timeout);

        // 返回数据（照相设备初始化完成）
        await Task.Delay(MockDelayMs, cancellationToken);
        yield return CreateResponse(seq, DisResponseCode.Processing, new JObject()
        {
            ["type"] = PhotoCaptureConstants.NotifyCaptureReady
        }, timeout);

        // 返回数据（按钮控制）
        await Task.Delay(MockDelayMs, cancellationToken);
        yield return CreateResponse(seq, DisResponseCode.Processing, new JObject()
        {
            ["type"] = PhotoCaptureConstants.NotifyButtonStatus,
            ["button"] = "Stop",
            ["enable"] = "false"
        }, timeout);

        // 模拟视频流，往ws中插入图片 持续一段时间
        for (var index = 0; index < VideoStreamFrameCount; index++)
        {
            if (cancellationToken.IsCancellationRequested)
                yield break;

            var imageBase64 = ReadTestImage();
            try
            {
                // 每0.1秒一张图片，插入发送到ws中
                await Task.Delay(MockDelayMs, cancellationToken);

                var clientsArray = _clients.ToArray(); // 避免并发修改异常
                foreach (var client in clientsArray)
                {
                    if (client.State == WebSocketState.Open)
                    {
                        var item = new JObject();
                        item["code"] = "0";
                        item["VideoFrame"] = imageBase64;
                        var str = JsonConvert.SerializeObject(item);
                        var bytes = Encoding.UTF8.GetBytes(str);
                        await client.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true,
                            cancellationToken);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                yield break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending video frame");
                // 不要重新抛出，继续处理其他帧
            }

            // 每隔一定帧数发送一个提示消息
            if (index % MessageIntervalFrames == 0 && index != VideoStreamFrameCount - 1)
            {
                yield return CreateResponse(seq, DisResponseCode.Processing, new JObject()
                {
                    ["type"] = PhotoCaptureConstants.NotifyMessage,
                    ["msg"] = $"不符合要求{index + 1}",
                    ["imgPath"] = imageBase64
                }, timeout);
            }
        }

        // 返回数据（相机已关闭）
        await Task.Delay(MockDelayMs, cancellationToken);
        yield return CreateResponse(seq, DisResponseCode.Processing, new JObject()
        {
            ["type"] = PhotoCaptureConstants.NotifyCameraClosed
        }, timeout);

        // 最后返回数据（拍照完成）
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DefaultTestImageName);
        await Task.Delay(ProcessingDelayMs, cancellationToken);

        // 解析照片类型
        var types = startCaptureParam.PhotoType.Split(',', StringSplitOptions.RemoveEmptyEntries);
        var mainType = types.Length > 0 ? types[0].Trim() : "ExitAndEntry";
        var cropTypes = types.Length > 1 ? types[1..].Select(t => t.Trim()).ToArray() : Array.Empty<string>();

        // 确定照片数量：2个类型时返回2张主照片，其他情况返回1张主照片
        var photoCount = types.Length == 2 ? 2 : 1;

        var photos = new JArray();
        for (var i = 0; i < photoCount; i++)
        {
            photos.Add(CreatePhotoJObject(path, mainType, cropTypes));
        }

        yield return CreateResponse(seq, DisResponseCode.Success, new JObject()
        {
            ["type"] = PhotoCaptureConstants.CaptureFinish,
            ["result"] = "True",
            ["photos"] = photos
        }, timeout);
    }

    private static JObject CreatePhotoJObject(string path, string mainType, string[] cropTypes)
    {
        var otherCropPhotos = new JArray();
        foreach (var cropType in cropTypes)
        {
            otherCropPhotos.Add(new JObject()
            {
                ["passed"] = "True",
                ["photoPath_Org"] = path,
                ["photoPath"] = path,
                ["nopassReason"] = "",
                ["needChangeClothes"] = "False",
                ["errorPhotoPath"] = path,
                ["allowManualPass"] = "False",
                ["photoType"] = cropType
            });
        }

        return new JObject()
        {
            ["passed"] = "True",
            ["photoPath_Org"] = path,
            ["photoPath"] = path,
            ["nopassReason"] = "",
            ["needChangeClothes"] = "False",
            ["errorPhotoPath"] = "",
            ["allowManualPass"] = "False",
            ["photoType"] = mainType,
            ["otherCropPhotos"] = otherCropPhotos
        };
    }

    public async Task<bool> StopCaptureAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _logger.LogDebug("StopCaptureAsync executed");

        await Task.Delay(MockDelayMs, cancellationToken);
        return true;
    }

    public async Task<bool> TakePhotoAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _logger.LogDebug("TakePhotoAsync executed");
        await Task.Delay(MockDelayMs, cancellationToken);
        return true;
    }

    /// <summary>
    /// 清理WebSocket资源
    /// </summary>
    private async Task CleanupWebSocketResourcesAsync()
    {
        if (_httpListener != null)
        {
            try
            {
                if (_httpListener.IsListening)
                    _httpListener.Stop();
                _httpListener.Close();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error while stopping HTTP listener");
            }
            finally
            {
                _httpListener = null;
            }
        }

        // 关闭所有WebSocket连接
        var clientsArray = _clients.ToArray();
        foreach (var client in clientsArray)
        {
            try
            {
                if (client.State == WebSocketState.Open)
                {
                    await client.CloseAsync(WebSocketCloseStatus.NormalClosure, "Service stopping",
                        CancellationToken.None);
                }

                client.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error while closing WebSocket client");
            }
        }

        // 清空客户端集合
        while (_clients.TryTake(out _))
        {
        }
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// 释放资源的具体实现
    /// </summary>
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed || !disposing) return;
        try
        {
            CleanupWebSocketResourcesAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during resource cleanup");
        }

        _disposed = true;
    }
}