using Newtonsoft.Json.Linq;

namespace EmpTech.DisOCRReader;

public interface IOCRReader
{
    Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default);

    Task<JObject?> ReadAsync(int? timeout = null, CancellationToken cancellationToken = default);
    
    Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default);
}