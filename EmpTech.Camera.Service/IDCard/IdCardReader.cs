using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using EmpTech.Camera.Utils.Extension;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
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
            await disWebSocketWrapper.SendMessageAsync(JsonConvert.SerializeObject(requestModel));
            var message = await disWebSocketWrapper.GetNextMessageAsync()
                .WithDisTimeOutAsync(EmpTechUnity.DisWebSocketOutTime);

            var receiveMsg = JObject.Parse(message);
            if (receiveMsg["seq"]?.ToString().Contains(DeviceName) ?? false)
            {
                if (receiveMsg.ContainsKey("cmd") && receiveMsg["cmd"]?.ToString() == OpenCmd)
                {
                    if (receiveMsg["code"]?.ToString() == "0")
                        return true;
                    else
                        throw new EmpTechException($"dis error: {receiveMsg["msg"]?.ToString()}",
                            receiveMsg["code"]?.ToString() ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
                }
            }

            throw new EmpTechException("The content read by the IDCardReader does not meet the requirements. ",
                ErrorCodeUnity.DisWebSocketResponseFormatError);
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

    public async Task<string> ReadAsync()
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = ReadCmd,
                Seq = BuildSeq(ReadCmd)
            };

            await disWebSocketWrapper.SendMessageAsync(JsonConvert.SerializeObject(requestModel));
            var message = await disWebSocketWrapper.GetNextMessageAsync()
                .WithDisTimeOutAsync(EmpTechUnity.DisWebSocketOutTime);
            var receiveMsg = JObject.Parse(message);
            if (receiveMsg["seq"]?.ToString().Contains(DeviceName) ?? false)
            {
                if (receiveMsg.ContainsKey("cmd") && receiveMsg["cmd"]?.ToString() == ReadCmd)
                {
                    if (receiveMsg["code"]?.ToString() == "0")
                        return receiveMsg["data"]?.ToString() ?? string.Empty;
                    else
                        throw new EmpTechException($"dis error: {receiveMsg["msg"]?.ToString()}", receiveMsg["code"]?.ToString() ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
                }
            }

            throw new EmpTechException($"The content read by the IDCardReader does not meet the requirements:{message} ", ErrorCodeUnity.DisWebSocketResponseFormatError);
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
            await disWebSocketWrapper.SendMessageAsync(JsonConvert.SerializeObject(requestModel));
            var message = await disWebSocketWrapper.GetNextMessageAsync()
                .WithDisTimeOutAsync(EmpTechUnity.DisWebSocketOutTime);

            var receiveMsg = JObject.Parse(message);
            if (receiveMsg["seq"]?.ToString().Contains(DeviceName) ?? false)
            {
                if (receiveMsg.ContainsKey("cmd") && receiveMsg["cmd"]?.ToString() == CloseCmd)
                {
                    if (receiveMsg["code"]?.ToString() == "0")
                        return true;
                    else
                        throw new EmpTechException($"dis error: {receiveMsg["msg"]?.ToString()}",
                            receiveMsg["code"]?.ToString() ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
                }
            }

            throw new EmpTechException("The content read by the IDCardReader does not meet the requirements. ",
                ErrorCodeUnity.DisWebSocketResponseFormatError);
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
            await disWebSocketWrapper.SendMessageAsync(JsonConvert.SerializeObject(requestModel));
            var message = await disWebSocketWrapper.GetNextMessageAsync()
                .WithDisTimeOutAsync(EmpTechUnity.DisWebSocketOutTime);
            ;
            var receiveMsg = JObject.Parse(message);
            if (receiveMsg["seq"]?.ToString().Contains(DeviceName) ?? false)
            {
                if (receiveMsg.ContainsKey("cmd") && receiveMsg["cmd"]?.ToString() == StopCmd)
                {
                    if (receiveMsg["code"]?.ToString() == "0")
                        return true;
                    else
                        throw new EmpTechException($"dis error: {receiveMsg["msg"]?.ToString()}",
                            receiveMsg["code"]?.ToString() ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
                }
            }

            throw new EmpTechException("The content read by the IDCardReader does not meet the requirements. ",
                ErrorCodeUnity.DisWebSocketResponseFormatError);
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