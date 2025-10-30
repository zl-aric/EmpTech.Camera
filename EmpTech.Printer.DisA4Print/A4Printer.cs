using EmpTech.DisService;
using EmpTech.Printer.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Printer.DisA4Print;

public class A4Printer(
    ILogger<A4Printer> logger,
    IOptionsMonitor<A4PrinterOption> printerOptions,
    DisWebSocketWrapper disWebSocketWrapper) : IPrinter
{
    public async Task<bool> OpenAsync(int? timeout = null,CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(A4PrinterConstants.DeviceName,
            A4PrinterConstants.OpenCmd, timeout, printerOptions.CurrentValue.Station, cancellationToken: cancellationToken);
        return responseModel.IsSuccess;
    }

    public Task<(bool result, string errorCode)> HealthCheckAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> PrintByEclAsync(ECLPrinterModel printerDto, int? timeout = null,CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestWithParamAsync(A4PrinterConstants.DeviceName,
            A4PrinterConstants.LayoutPrintCmd, printerDto, timeout, printerOptions.CurrentValue.Station, cancellationToken: cancellationToken);
        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null,CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(A4PrinterConstants.DeviceName,
            A4PrinterConstants.StopCmd, timeout, printerOptions.CurrentValue.Station, cancellationToken: cancellationToken);
        return responseModel.IsSuccess;
    }
}