using EmpTech.Core.Exceptions;
using EmpTech.DisService;
using EmpTech.Printer.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Printer.DisEntrySlipPrint;

public class EntrySlipPrinter(
    ILogger<EntrySlipPrinter> logger,
    IOptionsMonitor<EntrySlipOption> printerOptions,
    DisWebSocketWrapper disWebSocketWrapper)
    : IPrinter
{
    public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(EntrySlipPrinterConstants.DeviceName,
            EntrySlipPrinterConstants.OpenCmd, timeout, printerOptions.CurrentValue.Station,
            cancellationToken: cancellationToken);

        return responseModel.IsSuccess;
    }

    public async Task<(bool result, string errorCode)> HealthCheckAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var responseModel = await disWebSocketWrapper.RequestAsync(EntrySlipPrinterConstants.DeviceName,
                EntrySlipPrinterConstants.HealthCheckCmd, timeout, printerOptions.CurrentValue.Station,
                cancellationToken: cancellationToken);
            return (responseModel.IsSuccess, "");
        }
        catch (EmpTechException e)
        {
            logger.LogWarning(e, "凭条打印机健康检查失败");
            return (false, e.ErrorCode);
        }
        catch (Exception e)
        {
            logger.LogWarning(e, "凭条打印机健康检查失败");
            return (false, "");
        }
    }

    public async Task<bool> PrintByEclAsync(ECLPrinterModel model, int? timeout = null,
        CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestWithParamAsync(EntrySlipPrinterConstants.DeviceName,
            EntrySlipPrinterConstants.LayoutPrintCmd, model, timeout, printerOptions.CurrentValue.Station,
            cancellationToken: cancellationToken);
        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(EntrySlipPrinterConstants.DeviceName,
            EntrySlipPrinterConstants.StopCmd, timeout, printerOptions.CurrentValue.Station,
            cancellationToken: cancellationToken);

        return responseModel.IsSuccess;
    }
}