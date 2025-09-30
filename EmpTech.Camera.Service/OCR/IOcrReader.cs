using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.OCR;

public interface IOCRReader
{
    Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default);

    Task<JObject?> ReadAsync(int? timeout = null, CancellationToken cancellationToken = default);
    
    Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default);
}