﻿﻿using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.IDCard;

public class IdCardReader(ILogger<IdCardReader> logger, DisWebSocketWrapper disWebSocketWrapper)
    : IIdCardReader
{
    private const string OpenCmd = "Open";
    private const string CloseCmd = "Close";
    private const string ReadCmd = "Read";
    private const string StopCmd = "Stop";
    private const string DeviceName = "Dev_IDCard";

    private string BuildSeq(string cmd)
    {
        return $"{DeviceName}_{cmd}_{DateTime.Now.Ticks}";
    }

    public async Task<bool> OpenAsync(int? timeout = null)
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
                throw new EmpTechException($"The content read by the IDCardReader does not meet the requirements",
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
            logger.LogError("IdCardReader OpenAsync operation timed out");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "IdCardReader OpenAsync operation exception");
            throw;
        }
    }

    public async Task<JObject> ReadAsync(int? timeout = null)
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = ReadCmd,
                Seq = BuildSeq(ReadCmd),
                Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
            };

            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);
            if (responseModel == null)
                throw new EmpTechException($"The content read by the IDCardReader does not meet the requirements",
                    ErrorCodeUnity.DisWebSocketResponseFormatError);
            switch (responseModel.Code)
            {
                case "0":
                    return responseModel.Data;

                case "1030":
                    //1030 任务被强制取消
                    logger.LogWarning("ignoring response.{code}", responseModel.Code);
                    return default;

                default:
                    throw new EmpTechException($"dis error: {responseModel.Message}",
                        responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError);
            }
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

    public async Task<bool> CloseAsync(int? timeout = null)
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = CloseCmd,
                Seq = BuildSeq(CloseCmd),
                Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
            };
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);

            if (responseModel == null)
                throw new EmpTechException($"The content read by the IDCardReader does not meet the requirements",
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
            logger.LogError("IdCardReader OpenAsync operation timed out");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "IdCardReader OpenAsync operation exception");
            throw;
        }
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        try
        {
            DisRequestModel requestModel = new()
            {
                Cmd = StopCmd,
                Seq = BuildSeq(StopCmd),
                Async = DisWebSocketConstants.AsyncMode,
                Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
            };
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);

            if (responseModel == null)
                throw new EmpTechException($"The content read by the IDCardReader does not meet the requirements",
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