﻿using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.IDCard;

public class IdCardReader(ILogger<IdCardReader> logger, DisWebSocketWrapper disWebSocketWrapper)
    : IIdCardReader
{
    private string BuildSeq(string cmd)
    {
        return $"{IdCardConstants.DeviceName}_{cmd}_{DateTime.Now.Ticks}";
    }

    /// <summary>
    /// 通用的响应处理方法
    /// </summary>
    private bool HandleStandardResponse(DisResponseModel? responseModel, string operationName)
    {
        if (responseModel == null)
            throw new EmpTechException("The content read by the IDCardReader does not meet the requirements", ErrorCodeUnity.DisWebSocketResponseFormatError);

        return responseModel.Code switch
        {
            DisResponseCode.Success => true,
            DisResponseCode.Cancelled => LogAndReturnTrue(responseModel.Code),
            _ => throw new EmpTechException(string.Format("dis error: {0}", responseModel.Message),
                responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError)
        };
    }

    /// <summary>
    /// 处理ReadAsync的特殊响应
    /// </summary>
    private JObject? HandleReadResponse(DisResponseModel? responseModel)
    {
        if (responseModel == null)
            throw new EmpTechException("The content read by the IDCardReader does not meet the requirements", ErrorCodeUnity.DisWebSocketResponseFormatError);

        return responseModel.Code switch
        {
            DisResponseCode.Success => responseModel.Data,
            DisResponseCode.Cancelled => LogAndReturnDefault(responseModel.Code),
            _ => throw new EmpTechException(string.Format("dis error: {0}", responseModel.Message),
                responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError)
        };
    }

    private bool LogAndReturnTrue(string code)
    {
        logger.LogWarning("ignoring response.{code}", code);
        return true;
    }

    private JObject? LogAndReturnDefault(string code)
    {
        logger.LogWarning("ignoring response.{code}", code);
        return default;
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
            
            // StopCmd需要异步模式
            if (cmd == IdCardConstants.StopCmd)
            {
                requestModel.Async = DisWebSocketConstants.AsyncMode;
            }
            
            await disWebSocketWrapper.SendMessageAsync(requestModel);
            var responseModel = await disWebSocketWrapper.GetNextMessageAsync(requestModel.Seq);
            
            return responseHandler(responseModel);
        }
        catch (DisWebSocketTimeOutException)
        {
            logger.LogError("IdCardReader {Command} operation timed out", cmd);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "IdCardReader {Command} operation exception", cmd);
            throw;
        }
    }

    public async Task<bool> OpenAsync(int? timeout = null)
    {
        return await ExecuteRequestAsync(IdCardConstants.OpenCmd, 
            responseModel => HandleStandardResponse(responseModel, nameof(OpenAsync)), timeout);
    }

    public async Task<JObject> ReadAsync(int? timeout = null)
    {
        return await ExecuteRequestAsync(IdCardConstants.ReadCmd, 
            responseModel => HandleReadResponse(responseModel), timeout);
    }

    public async Task<bool> CloseAsync(int? timeout = null)
    {
        return await ExecuteRequestAsync(IdCardConstants.CloseCmd, 
            responseModel => HandleStandardResponse(responseModel, nameof(CloseAsync)), timeout);
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        return await ExecuteRequestAsync(IdCardConstants.StopCmd, 
            responseModel => HandleStandardResponse(responseModel, nameof(StopAsync)), timeout);
    }
}