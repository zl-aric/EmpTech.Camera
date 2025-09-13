using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Enums;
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
        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName,
            IdCardConstants.OpenCmd, timeout);

        return responseModel.IsSuccess;
    }

    public async Task<IdCardEntity?> ReadAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName,
            IdCardConstants.ReadCmd, timeout);

        if (responseModel.Data == null) return null;
        IdCardEntity entity = new()
        {
            Address = responseModel.Data["Address"]!.ToString().Trim(),
            No = responseModel.Data["zjhm"]!.ToString().Trim(),
            ExpiryDate = responseModel.Data["ExpiryDate"]!.ToString().Trim(),
            Name = responseModel.Data["xm"]!.ToString().Trim(),
            Sex = responseModel.Data["xb"]!.ToString().Trim() == "男"
                ? SexType.Man
                : (responseModel.Data["xb"]!.ToString().Trim() == "女" ? SexType.Women : SexType.Unknown),
            Nation = responseModel.Data["mz"]!.ToString().Trim(),
        };
        return entity;

    }

    public async Task<bool> CloseAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName,
            IdCardConstants.CloseCmd, timeout);

        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName,
            IdCardConstants.StopCmd, timeout);

        return responseModel.IsSuccess;
    }
}