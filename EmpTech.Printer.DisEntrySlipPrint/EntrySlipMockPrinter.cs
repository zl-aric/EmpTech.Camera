using EmpTech.Printer.Abstractions;

namespace EmpTech.Printer.DisEntrySlipPrint;

public class EntrySlipMockPrinter : IPrinter
{
    public async Task<bool> OpenAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public async Task<bool> PrintAsync(BasePrinterModel model, int? timeout = null)
    {
        return await Task.FromResult(true);
    }
}