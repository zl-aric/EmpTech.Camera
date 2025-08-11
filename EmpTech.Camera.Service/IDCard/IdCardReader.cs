using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.IDCard;

public class IdCardReader(ILogger<IdCardReader> logger, DisWebSocketWrapper disWebSocketWrapper)
    : ISingletonService
{
    private const string OpenCmd = "Open";
    private const string CloseCmd = "Close";
    private const string ReadCmd = "Read";
    private const string StopCmd = "Stop";
    private const string DeviceName = "Dev_IDCard";

    private string BuildSeq(string cmd)
    {
        return $"{DeviceName}_{cmd}_{DateTime.Now:yyyyMMddHHmmssfff}";
    }

    public async Task<bool> OpenAsync()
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
                        return true;

                    case "1030":
                    case "1031":
                        //1030 任务被强制取消，1031 外设库的trace消息，触发音频或者动作，咨询DIS团队，可以忽略
                        logger.LogWarning("ignoring response.{code}", responseModel.Code);
                        return true;

                    default:
                        throw new EmpTechException($"dis error: {responseModel.Message}", responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
                }
            }

            throw new EmpTechException($"The content read by the IDCardReader does not meet the requirements", ErrorCodeUnity.DisWebSocketResponseFormatError);
        }
        catch (DisWebSocketTimeOutException)
        {
            logger.LogError("IdCardReader OpenAsync operation timed out");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "IdCardReader OpenAsync operation exception");
            throw;
        }
    }

    public async Task<JObject> ReadAsync()
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = ReadCmd,
                Seq = BuildSeq(ReadCmd)
            };

            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);
            if (responseModel != null)
            {
                switch (responseModel.Code)
                {
                    case "0":
                        return responseModel.Data;

                    case "1030":
                    case "1031":
                        //1030 任务被强制取消，1031 外设库的trace消息，触发音频或者动作，咨询DIS团队，可以忽略
                        logger.LogWarning("ignoring response.{code}", responseModel.Code);
                        return default;

                    default:
                        throw new EmpTechException($"dis error: {responseModel.Message}", responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
                }
            }

            throw new EmpTechException($"The content read by the IDCardReader does not meet the requirements", ErrorCodeUnity.DisWebSocketResponseFormatError);
        }
        catch (DisWebSocketTimeOutException)
        {
            logger.LogError("IdCardReader ReadAsync operation timed out");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "IdCardReader ReadAsync operation exception");
            throw;
        }
    }

    public async Task<bool> CloseAsync()
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = CloseCmd,
                Seq = BuildSeq(CloseCmd)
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
                    case "1031":
                        //1030 任务被强制取消，1031 外设库的trace消息，触发音频或者动作，咨询DIS团队，可以忽略
                        logger.LogWarning("ignoring response.{code}", responseModel.Code);
                        return true;

                    default:
                        throw new EmpTechException($"dis error: {responseModel.Message}", responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
                }
            }

            throw new EmpTechException($"The content read by the IDCardReader does not meet the requirements", ErrorCodeUnity.DisWebSocketResponseFormatError);
        }
        catch (DisWebSocketTimeOutException)
        {
            logger.LogError("IdCardReader OpenAsync operation timed out");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "IdCardReader OpenAsync operation exception");
            throw;
        }
    }

    public async Task<bool> StopAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = StopCmd,
                Seq = BuildSeq(StopCmd),
                Async = "1"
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
                    case "1031":
                        //1030 任务被强制取消，1031 外设库的trace消息，触发音频或者动作，咨询DIS团队，可以忽略
                        logger.LogWarning("ignoring response.{code}", responseModel.Code);
                        return true;

                    default:
                        throw new EmpTechException($"dis error: {responseModel.Message}", responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
                }
            }

            throw new EmpTechException($"The content read by the IDCardReader does not meet the requirements", ErrorCodeUnity.DisWebSocketResponseFormatError);
        }
        catch (DisWebSocketTimeOutException)
        {
            logger.LogError("IdCardReader StopAsync operation timed out");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "IdCardReader StopAsync operation exception");
            throw;
        }
    }
}