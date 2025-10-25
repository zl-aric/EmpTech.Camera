using EmpTech.DisOCRReader;
using EmpTech.DisService;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.OCR;

public class OCRReader(
    ILogger<OCRReader> logger,
    DisWebSocketWrapper disWebSocketWrapper)
    : IOCRReader
{
    public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(OCRConstants.DeviceName,
            OCRConstants.OpenCmd, timeout, cancellationToken: cancellationToken);

        return responseModel.IsSuccess;
    }

    public async Task<JObject?> ReadAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(OCRConstants.DeviceName,
            OCRConstants.ReadCmd, timeout, cancellationToken: cancellationToken);
        
        return responseModel.Data as JObject;
    }

    public async Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(OCRConstants.DeviceName,
            OCRConstants.StopCmd, timeout, cancellationToken: cancellationToken);

        return responseModel.IsSuccess;
    }
}