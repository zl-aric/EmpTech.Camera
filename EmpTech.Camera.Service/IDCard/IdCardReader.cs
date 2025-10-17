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
    private CancellationTokenSource? _cts;

    public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        _cts?.Dispose();
        _cts = new CancellationTokenSource();

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            _cts?.Token ?? CancellationToken.None);
        
        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName, IdCardConstants.OpenCmd,
            timeout, cancellationToken: linkedCts.Token);
        return responseModel.IsSuccess;
    }

    public async Task<IdCardEntity?> ReadAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        // 合并外部传入的 token 和 StopAsync 的 token
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            _cts?.Token ?? CancellationToken.None);

        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName, IdCardConstants.ReadCmd,
            timeout, cancellationToken: linkedCts.Token);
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

    public async Task<bool> CloseAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        // 合并外部传入的 token 和 StopAsync 的 token
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            _cts?.Token ?? CancellationToken.None);

        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName, IdCardConstants.CloseCmd,
            timeout, cancellationToken: linkedCts.Token);
        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        if (_cts != null)
        {
            await _cts.CancelAsync();
            _cts.Dispose();
            _cts = null;
        }

        var responseModel = await disWebSocketWrapper.RequestAsync(IdCardConstants.DeviceName,
            IdCardConstants.StopCmd, timeout, cancellationToken: cancellationToken);
        return responseModel.IsSuccess;
    }
}