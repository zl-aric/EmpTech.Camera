using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.IDCard;

public static class IDCardExtension
{
    public static void AddIdCardReader(this IServiceCollection services)
    {
        var configuration = services.BuildServiceProvider().GetRequiredService<IConfiguration>();
        var providerType = configuration["IdCardReaderProvider"];
        if (providerType != null && providerType.Equals("mock", StringComparison.CurrentCultureIgnoreCase))
        {
            services.AddSingleton<IIdCardReader, IdCardMockReader>();
        }
        else
        {
            services.AddSingleton<IIdCardReader, IdCardReader>();
        }
    }
}