using EmpTech.Camera.Service.DISWrapper;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.OCR;

public class OCRReader(
    ILogger<OCRReader> logger,
    DisWebSocketWrapper disWebSocketWrapper)
    : IOCRReader
{
    public async Task<bool> OpenAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(OCRConstants.DeviceName,
            OCRConstants.OpenCmd, timeout);

        return responseModel.IsSuccess;
    }

    public async Task<JObject> ReadAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(OCRConstants.DeviceName,
            OCRConstants.ReadCmd, timeout);

        return responseModel.Data;
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(OCRConstants.DeviceName,
            OCRConstants.StopCmd, timeout);

        return responseModel.IsSuccess;
    }
}