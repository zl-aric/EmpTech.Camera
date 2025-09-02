using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.OCR;

public class OCRMockReader : IOCRReader
{
    public Task<bool> OpenAsync(int? timeout = null)
    {
        return Task.FromResult(true);
    }

    public Task<JObject> ReadAsync(int? timeout = null)
    {
        throw new NotImplementedException();
    }

    public Task<bool> StopAsync(int? timeout = null)
    {
        return Task.FromResult(true);
    }
}