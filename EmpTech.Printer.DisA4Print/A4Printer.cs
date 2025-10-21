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
    private const string ECLPath = "A4Printer.ecl";

    public async Task<bool> OpenAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(A4PrinterConstants.DeviceName,
            A4PrinterConstants.OpenCmd, timeout, printerOptions.CurrentValue.Station);
        return responseModel.IsSuccess;
    }

    public async Task<bool> PrintAsync(BasePrinterModel printerDto, int? timeout = null)
    {
        printerDto.CfgName = $"{AppContext.BaseDirectory}{ECLPath}";
        var responseModel = await disWebSocketWrapper.RequestWithParamAsync(A4PrinterConstants.DeviceName,
            A4PrinterConstants.LayoutPrintCmd, printerDto, timeout, printerOptions.CurrentValue.Station);
        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(A4PrinterConstants.DeviceName,
            A4PrinterConstants.StopCmd, timeout, printerOptions.CurrentValue.Station);
        return responseModel.IsSuccess;
    }
}