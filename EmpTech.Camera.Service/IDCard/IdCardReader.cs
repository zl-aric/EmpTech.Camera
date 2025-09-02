using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.IDCard;

public class IdCardReader(
    ILogger<IdCardReader> logger,
    DisWebSocketWrapper disWebSocketWrapper)
    : IIdCardReader
{
    public async Task<bool> OpenAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(IdCardConstants.DeviceName,
            IdCardConstants.OpenCmd, timeout);

        return responseModel.IsSuccess;
    }

    public async Task<JObject> ReadAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(IdCardConstants.DeviceName,
            IdCardConstants.ReadCmd, timeout);

        return responseModel.Data;
    }

    public async Task<bool> CloseAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(IdCardConstants.DeviceName,
            IdCardConstants.CloseCmd, timeout);

        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(IdCardConstants.DeviceName,
            IdCardConstants.StopCmd, timeout);

        return responseModel.IsSuccess;
    }
}