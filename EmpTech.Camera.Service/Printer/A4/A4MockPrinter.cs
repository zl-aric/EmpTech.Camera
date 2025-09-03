namespace EmpTech.Camera.Service.Printer.A4;

public class A4MockPrinter : IA4Printer
{
    public async Task<bool> OpenAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public async Task<bool> PrintAsync(A4PrinterDto printerDto, int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }
}