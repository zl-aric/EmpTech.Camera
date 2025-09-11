using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.OCR;

public class OCRMockReader : IOCRReader
{
    public async Task<bool> OpenAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public async Task<JObject> ReadAsync(int? timeout = null)
    {
        await Task.Delay(1000 * 60);
        return new JObject() { ["zjhm"] = "EP0031231" };
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }
}