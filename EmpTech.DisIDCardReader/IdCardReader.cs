using EmpTech.Core.Enums;
using EmpTech.DisService;
using Microsoft.Extensions.Logging;

namespace EmpTech.DisIDCardReader;

public class IdCardReader(
    ILogger<IdCardReader> logger,
    DisWebSocketWrapper disWebSocketWrapper)
    : IIdCardReader
{
    public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName, IdCardConstants.OpenCmd,
            timeout, cancellationToken: cancellationToken);
        return responseModel.IsSuccess;
    }

    public async Task<IdCardEntity?> ReadAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName, IdCardConstants.ReadCmd,
            timeout, cancellationToken: cancellationToken);
        if (responseModel.Data == null) return null;
        IdCardEntity entity = new()
        {
            No = responseModel.Data["sfzh"]!.ToString().Trim(),
            Name = responseModel.Data["xm"]!.ToString().Trim(),
            Sex = responseModel.Data["xb"]!.ToString().Trim() == "男"
                ? SexType.Man
                : responseModel.Data["xb"]!.ToString().Trim() == "女"
                    ? SexType.Women
                    : SexType.Unknown,
            Department = responseModel.Data["Department"]!.ToString().Trim(),
            Nation = responseModel.Data["mz"]!.ToString().Trim(),
            Address = responseModel.Data["Address"]!.ToString().Trim(),
            IssueDate = DateTime.ParseExact(responseModel.Data["IssueDate"]!.ToString().Trim(), "yyyyMMdd", null),
            BirthDate = DateTime.ParseExact(responseModel.Data["csrq"]!.ToString().Trim(), "yyyyMMdd", null)
        };
        var strExpiryDate = responseModel.Data["ExpiryDate"]!.ToString().Trim();
        entity.ExpiryDate = !string.IsNullOrWhiteSpace(strExpiryDate)
            ? DateTime.ParseExact(strExpiryDate, "yyyyMMdd", null)
            : DateTime.MaxValue;
        return entity;
    }

    public async Task<bool> CloseAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName, IdCardConstants.CloseCmd,
            timeout, cancellationToken: cancellationToken);
        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName,
            IdCardConstants.StopCmd, timeout, cancellationToken: cancellationToken);
        return responseModel.IsSuccess;
    }
}