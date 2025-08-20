using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.Service.PhotoCapture;

public class PhotoCaptureService(
    ILogger<PhotoCaptureService> logger,
    DisWebSocketWrapper disWebSocketWrapper) : IPhotoCaptureService, ISingletonService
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

    public async Task<bool> InitAsync()
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = InitCmd,
                Seq = BuildSeq(InitCmd)
            };
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);

            if (responseModel != null)
            {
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

            throw new EmpTechException($"The content read by the PhotoCaptureService does not meet the requirements",
                ErrorCodeUnity.DisWebSocketResponseFormatError);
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

    public async Task<string> OpenAsync()
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = OpenCmd,
                Seq = BuildSeq(OpenCmd)
            };
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);

            if (responseModel != null)
            {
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

            throw new EmpTechException($"The content read by the PhotoCaptureService does not meet the requirements",
                ErrorCodeUnity.DisWebSocketResponseFormatError);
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

    public async IAsyncEnumerable<DisResponseModel> StartCaptureAsync(StartCaptureParam startCaptureParam)
    {
        DisRequestModel<StartCaptureParam> requestModel = new()
        {
            Cmd = StartCaptureCmd,
            Seq = BuildSeq(StartCaptureCmd),
            Param = startCaptureParam
        };
        await disWebSocketWrapper.SendMessageAsync(requestModel);
        await foreach (var subResponse in disWebSocketWrapper.GetMessagesAsync(requestModel.Seq))
        {
            yield return subResponse;
        }
    }


    public async Task<bool> StopCaptureAsync()
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = StopCmd,
                Seq = BuildSeq(StopCmd)
            };
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);

            if (responseModel != null)
            {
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

            throw new EmpTechException($"The content read by the PhotoCaptureService does not meet the requirements",
                ErrorCodeUnity.DisWebSocketResponseFormatError);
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

    public async Task<bool> TakePhotoAsync()
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = TakePhotoCmd,
                Seq = BuildSeq(TakePhotoCmd)
            };
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);

            if (responseModel != null)
            {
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

            throw new EmpTechException($"The content read by the PhotoCaptureService does not meet the requirements",
                ErrorCodeUnity.DisWebSocketResponseFormatError);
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