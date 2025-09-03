using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.Printer.Photo;

public static class PhotoPrinterExtension
{
    public static void AddPhotoPrinter(this IServiceCollection services)
    {
        var configuration = services.BuildServiceProvider().GetRequiredService<IConfiguration>();
        var printerSetting = new PhotoPrinterSetting();
        var section = configuration.GetSection("PhotoPrinterProvider");
        section.Bind(printerSetting);
        services.Configure<PhotoPrinterSetting>(section);
        if (!printerSetting.IsReal)
        {
            services.AddSingleton<IPhotoPrinter, PhotoMockPrinter>();
        }
        else
        {
            services.AddSingleton<IPhotoPrinter, PhotoPrinter>();
        }
    }
}