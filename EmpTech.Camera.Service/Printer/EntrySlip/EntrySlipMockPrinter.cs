namespace EmpTech.Camera.Service.Printer.EntrySlip;

public class EntrySlipMockPrinter : IEntrySlipPrinter
{
    public async Task<bool> OpenAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public async Task<bool> PrintAsync(EntrySlipPrinterDto printerDto, int? timeout = null)
    {
        await Task.Delay(3000);
        return await Task.FromResult(true);
    }
}