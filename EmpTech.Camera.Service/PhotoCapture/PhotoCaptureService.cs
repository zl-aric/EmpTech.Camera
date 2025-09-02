using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.Service.PhotoCapture;

public class PhotoCaptureService(
    ILogger<PhotoCaptureService> logger,
    DisWebSocketWrapper disWebSocketWrapper) : IPhotoCaptureService
{
    public async Task<bool> InitAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(PhotoCaptureConstants.DeviceName,
            PhotoCaptureConstants.InitCmd, timeout);

        return responseModel.IsSuccess;
    }

    public async Task<string> OpenAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(PhotoCaptureConstants.DeviceName,
            PhotoCaptureConstants.OpenCmd, timeout);

        return responseModel.Code switch
        {
            DisResponseCode.Success => responseModel.Data["video_url"][0][responseModel.Posidx].ToString(),
            DisResponseCode.Cancelled => LogAndReturnEmpty(responseModel.Code),
            _ => throw new EmpTechException($"dis error: {responseModel.Message}",
                responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError)
        };
    }

    private string LogAndReturnEmpty(string code)
    {
        logger.LogWarning("OpenAsync was cancelled with code {Code}", code);
        return string.Empty;
    }

    public IAsyncEnumerable<DisResponseModel> StartCaptureAsync(StartCaptureParam startCaptureParam,
        int? timeout = null) => disWebSocketWrapper.StreamWithParamAsync(PhotoCaptureConstants.DeviceName,
        PhotoCaptureConstants.StartCaptureCmd, startCaptureParam, timeout);

    public async Task<bool> StopCaptureAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(PhotoCaptureConstants.DeviceName,
            PhotoCaptureConstants.StopCmd, timeout);

        return responseModel.IsSuccess;
    }

    public async Task<bool> TakePhotoAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(PhotoCaptureConstants.DeviceName,
            PhotoCaptureConstants.TakePhotoCmd, timeout);

        return responseModel.IsSuccess;
    }
}