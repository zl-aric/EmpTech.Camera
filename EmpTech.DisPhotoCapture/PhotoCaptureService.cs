using EmpTech.DisService;
using Microsoft.Extensions.Logging;

namespace EmpTech.DisPhotoCapture;

public class PhotoCaptureService(
    ILogger<PhotoCaptureService> logger,
    DisWebSocketWrapper disWebSocketWrapper) : IPhotoCaptureService
{
    public bool HasInit { get; set; }

    public async Task<bool> InitAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("相机初始化开始");
        if (this.HasInit)
        {
            logger.LogInformation("相机初始化已经完成，跳过");
            return true;
        }

        var responseModel = await disWebSocketWrapper.RequestAsync(PhotoCaptureConstants.DeviceName,
            PhotoCaptureConstants.InitCmd, timeout, cancellationToken: cancellationToken);
        this.HasInit = responseModel.IsSuccess;
        logger.LogInformation($"相机初始化完成，结果:{HasInit}");
        return responseModel.IsSuccess;
    }

    public async Task<string> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(PhotoCaptureConstants.DeviceName,
            PhotoCaptureConstants.OpenCmd, timeout, cancellationToken: cancellationToken);

        return responseModel.Code switch
        {
            DisResponseCode.Success => responseModel.Data["video_url"][0][responseModel.Posidx].ToString(),
            DisResponseCode.Cancelled => LogAndReturnEmpty(responseModel.Code),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    private string LogAndReturnEmpty(string code)
    {
        logger.LogWarning("OpenAsync was cancelled with code {Code}", code);
        return string.Empty;
    }

    public IAsyncEnumerable<DisResponseModel> StartCaptureAsync(StartCaptureParam startCaptureParam,
        int? timeout = null, CancellationToken cancellationToken = default) => disWebSocketWrapper.StreamWithParamAsync(
        PhotoCaptureConstants.DeviceName,
        PhotoCaptureConstants.StartCaptureCmd, startCaptureParam, timeout, cancellationToken: cancellationToken);

    public async Task<bool> StopCaptureAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var responseModel = await disWebSocketWrapper.RequestAsync(PhotoCaptureConstants.DeviceName,
                PhotoCaptureConstants.StopCmd, timeout, cancellationToken: cancellationToken);
            return responseModel.IsSuccess;
        }
        catch (Exception e)
        {
            logger.LogWarning(e,"发送停止拍照指令发生异常,该错误可以忽略");
            return false;
        }
    }

    public async Task<bool> TakePhotoAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(PhotoCaptureConstants.DeviceName,
            PhotoCaptureConstants.TakePhotoCmd, timeout, cancellationToken: cancellationToken);

        return responseModel.IsSuccess;
    }
}