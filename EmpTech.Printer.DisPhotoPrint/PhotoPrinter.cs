using EmpTech.DisService;
using EmpTech.Printer.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Printer.DisPhotoPrint;

public class PhotoPrinter(
    ILogger<PhotoPrinter> logger,
    IOptionsMonitor<PhotoPrinterOption> printerOptions,
    DisWebSocketWrapper disWebSocketWrapper) : IPrinter
{
    public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(PhotoPrinterConstants.DeviceName,
            PhotoPrinterConstants.OpenCmd, timeout, printerOptions.CurrentValue.Station,
            cancellationToken: cancellationToken);
        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(PhotoPrinterConstants.DeviceName,
            PhotoPrinterConstants.StopCmd, timeout, printerOptions.CurrentValue.Station,
            cancellationToken: cancellationToken);
        return responseModel.IsSuccess;
    }

    public Task<(bool result, string errorCode)> HealthCheckAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> PrintByEclAsync(ECLPrinterModel model, int? timeout = null,
        CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestWithParamAsync(PhotoPrinterConstants.DeviceName,
            PhotoPrinterConstants.LayoutPrintCmd, model, timeout, printerOptions.CurrentValue.Station,
            cancellationToken: cancellationToken);
        return responseModel.IsSuccess;
    }
}