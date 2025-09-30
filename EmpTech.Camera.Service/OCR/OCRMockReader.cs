using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.OCR;

public class OCRMockReader(ILogger<OCRMockReader> logger, IOptionsMonitor<OCROption> options) : IOCRReader
{
    private CancellationTokenSource? _cts;

    public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("OpenAsync executed");
        _cts = new CancellationTokenSource();
        await Task.Delay(100, cancellationToken);
        return true;
    }

    public async Task<JObject?> ReadAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("ReadAsync executed");

        // 合并外部传入的 token 和 StopAsync 的 token
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            _cts?.Token ?? CancellationToken.None);

        await Task.Delay(options.CurrentValue.MockTime * 1000, linkedCts.Token);
        var entity = new JObject() { ["zjhm"] = "EP0031231" };
        return entity;
    }

    public async Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("StopAsync executed");
        if (_cts == null) return true;
        await _cts.CancelAsync();
        _cts.Dispose();
        _cts = null;
        return true;
    }
}