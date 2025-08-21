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
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = InitCmd,
                Seq = BuildSeq(InitCmd),
                Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
            };
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);

            if (responseModel == null)
                throw new EmpTechException(
                    $"The content read by the PhotoCaptureService does not meet the requirements",
                    ErrorCodeUnity.DisWebSocketResponseFormatError);
            switch (responseModel.Code)
            {
                case "0":
                    return true;

                case "1030":
                    //1030 任务被强制取消
                    logger.LogWarning("ignoring response.{code}", responseModel.Code);
                    return true;

                default:
                    throw new EmpTechException($"dis error: {responseModel.Message}",
                        responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
            }
        }
        catch (DisWebSocketTimeOutException)
        {
            logger.LogError("PhotoCaptureService InitAsync operation timed out");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "PhotoCaptureService InitAsync operation exception");
            throw;
        }
    }

    public async Task<string> OpenAsync(int? timeout = null)
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = OpenCmd,
                Seq = BuildSeq(OpenCmd),
                Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
            };
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);

            if (responseModel == null)
                throw new EmpTechException(
                    $"The content read by the PhotoCaptureService does not meet the requirements",
                    ErrorCodeUnity.DisWebSocketResponseFormatError);
            switch (responseModel.Code)
            {
                case "0":
                    return responseModel.Data["video_url"][0][responseModel.Posidx].ToString();

                case "1030":
                    //1030 任务被强制取消
                    logger.LogWarning("ignoring response.{code}", responseModel.Code);
                    return string.Empty;

                default:
                    throw new EmpTechException($"dis error: {responseModel.Message}",
                        responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
            }
        }
        catch (DisWebSocketTimeOutException)
        {
            logger.LogError("PhotoCaptureService OpenAsync operation timed out");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "PhotoCaptureService OpenAsync operation exception");
            throw;
        }
    }

    public async IAsyncEnumerable<DisResponseModel> StartCaptureAsync(StartCaptureParam startCaptureParam,int? timeout = null)
    {
        DisRequestModel<StartCaptureParam> requestModel = new()
        {
            Cmd = StartCaptureCmd,
            Seq = BuildSeq(StartCaptureCmd),
            Param = startCaptureParam,
            Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
        };
        await disWebSocketWrapper.SendMessageAsync(requestModel);
        await foreach (var subResponse in disWebSocketWrapper.GetMessagesAsync(requestModel.Seq))
        {
            yield return subResponse;
        }
    }


    public async Task<bool> StopCaptureAsync(int? timeout = null)
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = StopCmd,
                Seq = BuildSeq(StopCmd),
                Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
            };
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);

            if (responseModel == null)
                throw new EmpTechException(
                    $"The content read by the PhotoCaptureService does not meet the requirements",
                    ErrorCodeUnity.DisWebSocketResponseFormatError);
            switch (responseModel.Code)
            {
                case "0":
                    return true;

                case "1030":
                    //1030 任务被强制取消
                    logger.LogWarning("ignoring response.{code}", responseModel.Code);
                    return true;

                default:
                    throw new EmpTechException($"dis error: {responseModel.Message}",
                        responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
            }
        }
        catch (DisWebSocketTimeOutException)
        {
            logger.LogError("PhotoCaptureService StopCaptureAsync operation timed out");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "PhotoCaptureService StopCaptureAsync operation exception");
            throw;
        }
    }

    public async Task<bool> TakePhotoAsync(int? timeout = null)
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = TakePhotoCmd,
                Seq = BuildSeq(TakePhotoCmd),
                Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
            };
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);

            if (responseModel == null)
                throw new EmpTechException(
                    $"The content read by the PhotoCaptureService does not meet the requirements",
                    ErrorCodeUnity.DisWebSocketResponseFormatError);
            switch (responseModel.Code)
            {
                case "0":
                    return true;

                case "1030":
                    //1030 任务被强制取消
                    logger.LogWarning("ignoring response.{code}", responseModel.Code);
                    return true;

                default:
                    throw new EmpTechException($"dis error: {responseModel.Message}",
                        responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
            }
        }
        catch (DisWebSocketTimeOutException)
        {
            logger.LogError("PhotoCaptureService TakePhotoAsync operation timed out");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "PhotoCaptureService TakePhotoAsync operation exception");
            throw;
        }
    }
}