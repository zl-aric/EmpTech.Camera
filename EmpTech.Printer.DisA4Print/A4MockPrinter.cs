using EmpTech.Printer.Abstractions;

namespace EmpTech.Camera.Service.Printer.A4;

public class A4MockPrinter : IPrinter
{
    public async Task<bool> OpenAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public async Task<bool> PrintByEclAsync(ECLPrinterModel model, int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }
}