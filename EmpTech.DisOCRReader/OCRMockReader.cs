using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.DisOCRReader;

public class OCRMockReader(ILogger<OCRMockReader> logger) : IOCRReader
{

    public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("OpenAsync executed");
        await Task.Delay(100, cancellationToken);
        return true;
    }

    public async Task<JObject?> ReadAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("ReadAsync executed");

        await Task.Delay(10 * 1000, cancellationToken);
        var entity = new JObject() { ["zjhm"] = "EP0031231" };
        return entity;
    }

    public Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("StopAsync executed");
     
        return Task.FromResult(true);
    }
}