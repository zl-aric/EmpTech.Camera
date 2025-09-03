using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.OCR;

public class OCRMockReader : IOCRReader
{
    public async Task<bool> OpenAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public Task<JObject> ReadAsync(int? timeout = null)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }
}