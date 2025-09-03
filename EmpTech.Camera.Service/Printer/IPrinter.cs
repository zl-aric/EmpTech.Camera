using EmpTech.Camera.Service.Printer.EntrySlip;

namespace EmpTech.Camera.Service.Printer;

public interface IPrinter
{
    Task<bool> OpenAsync(int? timeout = null);
    
    Task<bool> StopAsync(int? timeout = null);
}