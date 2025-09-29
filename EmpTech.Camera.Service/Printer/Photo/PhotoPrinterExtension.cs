using EmpTech.Camera.Service.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.Printer.Photo;

public static class PhotoPrinterExtension
{
    public static void AddPhotoPrinter(this IServiceCollection services)
    {
        services.AddKeyedSingleton<IPhotoPrinter, PhotoMockPrinter>(PrinterConstants.PhotoMockKey);
        services.AddKeyedSingleton<IPhotoPrinter, PhotoPrinter>(PrinterConstants.PhotoRealKey);
    }
}