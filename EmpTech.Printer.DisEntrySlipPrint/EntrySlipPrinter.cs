using EmpTech.DisService;
using EmpTech.Printer.Abstractions;
using EmpTech.Printer.DisEntrySlipPrint;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.Service.Printer.EntrySlip;

public class EntrySlipPrinter(
    ILogger<EntrySlipPrinter> logger,
    IOptionsMonitor<EntrySlipOption> printerOptions,
    DisWebSocketWrapper disWebSocketWrapper)
    : IPrinter
{
    private const string ECLPath = "EntrySlipPrinter.ecl";

    public async Task<bool> OpenAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(EntrySlipPrinterConstants.DeviceName,
            EntrySlipPrinterConstants.OpenCmd, timeout, printerOptions.CurrentValue.Station);

        return responseModel.IsSuccess;
    }

    public async Task<bool> PrintAsync(BasePrinterModel model, int? timeout = null)
    {
        model.CfgName = $"{AppContext.BaseDirectory}{ECLPath}";
        var responseModel = await disWebSocketWrapper.RequestWithParamAsync(EntrySlipPrinterConstants.DeviceName,
            EntrySlipPrinterConstants.LayoutPrintCmd, model, timeout, printerOptions.CurrentValue.Station);
        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(EntrySlipPrinterConstants.DeviceName,
            EntrySlipPrinterConstants.StopCmd, timeout, printerOptions.CurrentValue.Station);

        return responseModel.IsSuccess;
    }
}