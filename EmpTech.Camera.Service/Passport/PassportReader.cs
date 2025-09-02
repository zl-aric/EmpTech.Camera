using EmpTech.Camera.Service.DISWrapper;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.Passport;

public class PassportReader(
    ILogger<PassportReader> logger,
    DisWebSocketWrapper disWebSocketWrapper)
    : IPassportReader
{
    public async Task<bool> OpenAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(PassportConstants.DeviceName,
            PassportConstants.OpenCmd, timeout);

        return responseModel.IsSuccess;
    }

    public async Task<JObject> ReadAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(PassportConstants.DeviceName,
            PassportConstants.ReadCmd, timeout);

        return responseModel.Data;
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(PassportConstants.DeviceName,
            PassportConstants.StopCmd, timeout);

        return responseModel.IsSuccess;
    }
}