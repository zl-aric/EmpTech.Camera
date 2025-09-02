using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.OCR;

public interface IOCRReader
{
    Task<bool> OpenAsync(int? timeout = null);

    Task<JObject> ReadAsync(int? timeout = null);
    
    Task<bool> StopAsync(int? timeout = null);
}