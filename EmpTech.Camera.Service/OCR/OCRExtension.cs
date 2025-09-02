using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.OCR;

public static class OCRExtension
{
    public static void AddIdCardReader(this IServiceCollection services)
    {
        var configuration = services.BuildServiceProvider().GetRequiredService<IConfiguration>();
        var providerType = configuration["OCRReaderProvider"];
        if (providerType != null && providerType.Equals("mock", StringComparison.CurrentCultureIgnoreCase))
        {
            services.AddSingleton<IOCRReader, OCRMockReader>();
        }
        else
        {
            services.AddSingleton<IOCRReader, OCRReader>();
        }
    }
}