using EmpTech.Camera.Service.DISWrapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.Service.Printer.EntrySlip;

public class EntrySlipPrinter(
    ILogger<EntrySlipPrinter> logger,
    IOptionsMonitor<EntrySlipPrinterSetting> printerOptions,
    DisWebSocketWrapper disWebSocketWrapper)
    : IEntrySlipPrinter
{
    private const string ECLPath = "Printer/EntrySlip/EntrySlipPrinter.ecl";

    public async Task<bool> OpenAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(PrinterConstants.EntrySlipDeviceName,
            PrinterConstants.OpenCmd, timeout, printerOptions.CurrentValue.Station);

        return responseModel.IsSuccess;
    }

    public async Task<bool> PrintAsync(EntrySlipPrinterDto printerDto, int? timeout = null)
    {
        printerDto.CfgName = $"{AppContext.BaseDirectory}{ECLPath}";
        var responseModel = await disWebSocketWrapper.RequestWithParamAsync(PrinterConstants.EntrySlipDeviceName,
            PrinterConstants.LayoutPrintCmd, printerDto, timeout, printerOptions.CurrentValue.Station);
        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(PrinterConstants.EntrySlipDeviceName,
            PrinterConstants.StopCmd, timeout, printerOptions.CurrentValue.Station);

        return responseModel.IsSuccess;
    }
}