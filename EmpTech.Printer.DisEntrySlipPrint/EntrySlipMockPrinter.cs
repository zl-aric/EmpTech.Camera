using EmpTech.Printer.Abstractions;

namespace EmpTech.Printer.DisEntrySlipPrint;

public class EntrySlipMockPrinter : IPrinter
{
    public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(true);
    }

    public async Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(true);
    }

    public async Task<(bool result, string errorCode)> HealthCheckAsync(int? timeout = null,
        CancellationToken cancellationToken = default)
    {
        return await Task.FromResult((true, ""));
    }

    public async Task<bool> PrintByEclAsync(ECLPrinterModel model, int? timeout = null,
        CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(true);
    }
}