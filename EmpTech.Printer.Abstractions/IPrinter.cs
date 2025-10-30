namespace EmpTech.Printer.Abstractions;

public interface IPrinter
{
    Task<bool> HealthCheckAsync(int? timeout = null, CancellationToken cancellationToken = default);
    
    Task<bool> PrintByEclAsync(ECLPrinterModel model, int? timeout = null,
        CancellationToken cancellationToken = default);

    Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default);

    Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default);
}