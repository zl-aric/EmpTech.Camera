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
    private string BuildSeq(string cmd)
    {
        return $"{PhotoCaptureConstants.DeviceName}_{cmd}_{DateTime.Now.Ticks}";
    }
    
    /// <summary>
    /// 通用的响应处理方法
    /// </summary>
    private bool HandleStandardResponse(DisResponseModel? responseModel, string operationName)
    {
        if (responseModel == null)
            throw new EmpTechException(
                "The content read by the PhotoCaptureService does not meet the requirements",
                ErrorCodeUnity.DisWebSocketResponseFormatError);
                
        return responseModel.Code switch
        {
            DisResponseCode.Success => true,
            DisResponseCode.Cancelled => LogAndReturnTrue(operationName, responseModel.Code),
            _ => throw new EmpTechException($"dis error: {responseModel.Message}",
                responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError)
        };
    }
    
    private bool LogAndReturnTrue(string operationName, string code)
    {
        logger.LogWarning("Operation {Operation} was cancelled with code {Code}", operationName, code);
        return true;
    }
    
    /// <summary>
    /// 通用的请求执行方法
    /// </summary>
    private async Task<T> ExecuteRequestAsync<T>(string cmd, Func<DisResponseModel, T> responseHandler, int? timeout = null)
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = cmd,
                Seq = BuildSeq(cmd),
                Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
            };
            
            if (cmd == PhotoCaptureConstants.StopCmd)
            {
                requestModel.Async = DisWebSocketConstants.AsyncMode;
            }
            
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);
            
            return responseHandler(responseModel);
        }
        catch (DisWebSocketTimeOutException)
        {
            logger.LogError("PhotoCaptureService {Command} operation timed out", cmd);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "PhotoCaptureService {Command} operation exception", cmd);
            throw;
        }
    }

    public async Task<bool> InitAsync(int? timeout = null)
    {
        return await ExecuteRequestAsync(PhotoCaptureConstants.InitCmd, 
            responseModel => HandleStandardResponse(responseModel, "InitAsync"), timeout);
    }

    public async Task<string> OpenAsync(int? timeout = null)
    {
        return await ExecuteRequestAsync(PhotoCaptureConstants.OpenCmd, responseModel =>
        {
            if (responseModel == null)
                throw new EmpTechException(
                    "The content read by the PhotoCaptureService does not meet the requirements",
                    ErrorCodeUnity.DisWebSocketResponseFormatError);
                    
            return responseModel.Code switch
            {
                DisResponseCode.Success => responseModel.Data["video_url"][0][responseModel.Posidx].ToString(),
                DisResponseCode.Cancelled => LogAndReturnEmpty(responseModel.Code),
                _ => throw new EmpTechException($"dis error: {responseModel.Message}",
                    responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError)
            };
        }, timeout);
    }
    
    private string LogAndReturnEmpty(string code)
    {
        logger.LogWarning("OpenAsync was cancelled with code {Code}", code);
        return string.Empty;
    }

    public async IAsyncEnumerable<DisResponseModel> StartCaptureAsync(StartCaptureParam startCaptureParam, int? timeout = null)
    {
        DisRequestModel<StartCaptureParam> requestModel = new()
        {
            Cmd = PhotoCaptureConstants.StartCaptureCmd,
            Seq = BuildSeq(PhotoCaptureConstants.StartCaptureCmd),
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
        return await ExecuteRequestAsync(PhotoCaptureConstants.StopCmd, 
            responseModel => HandleStandardResponse(responseModel, "StopCaptureAsync"), timeout);
    }

    public async Task<bool> TakePhotoAsync(int? timeout = null)
    {
        return await ExecuteRequestAsync(PhotoCaptureConstants.TakePhotoCmd, 
            responseModel => HandleStandardResponse(responseModel, "TakePhotoAsync"), timeout);
    }
}