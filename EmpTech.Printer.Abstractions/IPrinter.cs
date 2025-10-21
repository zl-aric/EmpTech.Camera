namespace EmpTech.Printer.Abstractions;

public interface IPrinter
{
    Task<bool> PrintAsync(BasePrinterModel model, int? timeout = null);

    Task<bool> OpenAsync(int? timeout = null);
    
    Task<bool> StopAsync(int? timeout = null);
}