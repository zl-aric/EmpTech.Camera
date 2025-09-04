using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Localization;

public static class LocalizationExtensions
{
    public static void AddLocalization(this IServiceCollection services)
    {
        var configuration = services.BuildServiceProvider().GetRequiredService<IConfiguration>();
        var printerSetting = new LocalizationSetting();
        var section = configuration.GetSection("LocalizationProvider");
        section.Bind(printerSetting);
        services.Configure<LocalizationSetting>(section);
        services.AddSingleton<ILocalizationService, LocalizationService>();
    }
}