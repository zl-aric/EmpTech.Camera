using System.Drawing;
using System.Net;
using System.Net.Mime;
using System.Net.WebSockets;
using System.Text;
using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Utils;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using SkiaSharp;

namespace EmpTech.Camera.Service.PhotoCapture;

public class PhotoCaptureMockService(ILogger<PhotoCaptureMockService> logger) : IPhotoCaptureService
{
    private HttpListener _httpListener;
    private List<WebSocket> _clients = [];
    private const string InitCmd = "init";
    private const string OpenCmd = "Open";
    private const string StartCaptureCmd = "Start";
    private const string StopCmd = "Stop";
    private const string TakePhotoCmd = "TakeCandidPhoto";
    private const string DeviceName = "TRSRT_PhotoCapturer";

    private string BuildSeq(string cmd)
    {
        return $"{DeviceName}_{cmd}_{DateTime.Now.Ticks}";
    }

    public async Task<bool> InitAsync(int? timeout = null)
    {
        logger.LogDebug("InitAsync executed");
        await Task.Delay(100);
        return true;
    }

    public async Task<string> OpenAsync(int? timeout = null)
    {
        logger.LogDebug("OpenAsync executed");
        _httpListener = new HttpListener();
        string url = "http://localhost:5000/ws/";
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

                    logger.LogDebug("New WebSocket client connected");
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
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testphoto.jpg");
        byte[] imageBytes = File.ReadAllBytes(path);
        // 转换成 Base64 字符串
        var base64String = Convert.ToBase64String(imageBytes);
        return base64String;
    }

    /// <summary>
    /// 根据文字生成图片
    /// </summary>
    private string CreateTextImage(string text, int width, int height)
    {
        using (var bitmap = new SKBitmap(width, height))
        using (var canvas = new SKCanvas(bitmap))
        {
            // 设置背景白色
            canvas.Clear(SKColors.White);

            var paint = new SKPaint
            {
                Color = SKColors.Black,
                IsAntialias = true,
                TextSize = 48,
                IsStroke = false
            };

            // 计算文字宽度，水平居中
            float textWidth = paint.MeasureText(text);
            float x = (width - textWidth) / 2;
            float y = (height + paint.TextSize) / 2;

            canvas.DrawText(text, x, y, paint);

            using (var image = SKImage.FromBitmap(bitmap))
            using (var data = image.Encode(SKEncodedImageFormat.Jpeg, 100))
            {
                return Convert.ToBase64String(data.ToArray());
            }
        }
    }

    public async IAsyncEnumerable<DisResponseModel> StartCaptureAsync(StartCaptureParam startCaptureParam,
        int? timeout = null)
    {
        logger.LogDebug("StartCaptureAsync executed");
        var seq = BuildSeq(StartCaptureCmd);
        //模拟返回数据（开始执行）
        await Task.Delay(100);
        yield return new DisResponseModel()
        {
            Cmd = StartCaptureCmd,
            Code = "1031",
            Datetime = DateTime.Now.ToString("yyyyMMddHHmmss"),
            Posidx = "00",
            Seq = seq,
            Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString(),
            Data = new JObject()
            {
                ["type"] = "NotifyStartFinished"
            }
        };
        //返回数据（照相设备初始化完成）此时可以开始显示视频流
        await Task.Delay(100);
        yield return new DisResponseModel()
        {
            Cmd = StartCaptureCmd,
            Code = "1031",
            Datetime = DateTime.Now.ToString("yyyyMMddHHmmss"),
            Posidx = "00",
            Seq = seq,
            Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString(),
            Data = new JObject()
            {
                ["type"] = "NotifyCaptureReady"
            }
        };
        //返回数据（按钮控制）格式  【控制中止按钮状态，在初始化过程中和开始拍照后不可用，其余时间可用】
        await Task.Delay(100);
        yield return new DisResponseModel()
        {
            Cmd = StartCaptureCmd,
            Code = "1031",
            Datetime = DateTime.Now.ToString("yyyyMMddHHmmss"),
            Posidx = "00",
            Seq = seq,
            Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString(),
            Data = new JObject()
            {
                ["type"] = "NotifyButtonStatus",
                ["button"] = "Stop",
                ["enable"] = "false"
            }
        };

        //模拟视频流，往ws中插入图片 持续十秒，前9秒的图片，提示消息
        for (var index = 0; index < 100; index++)
        {
            var imageBase64 = ReadTestImage();
            try
            {
                //每0.1秒一张图片，插入发送到ws中
                await Task.Delay(100);
                foreach (var client in _clients)
                {
                    var bytes = Encoding.UTF8.GetBytes(imageBase64);
                    await client.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true,
                        CancellationToken.None);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

            //每1秒 发送一个提示消息
            if (index % 9 == 0 && index != 99)
            {
                yield return new DisResponseModel()
                {
                    Cmd = StartCaptureCmd,
                    Code = "1031",
                    Datetime = DateTime.Now.ToString("yyyyMMddHHmmss"),
                    Posidx = "00",
                    Seq = seq,
                    Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString(),
                    Data = new JObject()
                    {
                        ["type"] = "NotifyMessage",
                        ["msg"] = $"不符合要求{index + 1}",
                        ["imgPath"] = imageBase64
                    }
                };
            }
        }

        //返回数据（相机已关闭）格式   【此时隐藏视频流，显示处理中动画】
        await Task.Delay(100);
        yield return new DisResponseModel()
        {
            Cmd = StartCaptureCmd,
            Code = "1031",
            Datetime = DateTime.Now.ToString("yyyyMMddHHmmss"),
            Posidx = "00",
            Seq = seq,
            Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString(),
            Data = new JObject()
            {
                ["type"] = "NotifyCameraClosed"
            }
        };

        //最后 返回数据（拍照完成）格式   
        await Task.Delay(5000);
        yield return new DisResponseModel()
        {
            Cmd = StartCaptureCmd,
            Code = "0",
            Datetime = DateTime.Now.ToString("yyyyMMddHHmmss"),
            Posidx = "00",
            Seq = seq,
            Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString(),
            Data = new JObject()
            {
                ["type"] = "CaptureFinish",
                ["Result"] = "true",
                ["photos"] = new JArray()
                {
                    new JObject()
                    {
                        ["passed"] = "true",
                        ["photoPath_Org"] = "avares://EmpTech.Camera.App/Assets/testphoto.jpg",
                        ["photoPath"] = "avares://EmpTech.Camera.App/Assets/testphoto.jpg",
                        ["nopassReason"] = "",
                        ["needChangeClothes"] = "false"
                    },
                    new JObject()
                    {
                        ["passed"] = "true",
                        ["photoPath_Org"] = "avares://EmpTech.Camera.App/Assets/testphoto.jpg",
                        ["photoPath"] = "avares://EmpTech.Camera.App/Assets/testphoto.jpg",
                        ["nopassReason"] = "",
                        ["needChangeClothes"] = "false"
                    }
                }
            }
        };
    }

    public async Task<bool> StopCaptureAsync(int? timeout = null)
    {
        logger.LogDebug("StopCaptureAsync executed");
        await Task.Delay(100);
        return true;
    }

    public async Task<bool> TakePhotoAsync(int? timeout = null)
    {
        logger.LogDebug("TakePhotoAsync executed");
        await Task.Delay(100);
        return true;
    }
}