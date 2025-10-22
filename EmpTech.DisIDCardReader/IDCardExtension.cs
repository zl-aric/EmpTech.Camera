using EmpTech.DisService;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.DisIDCardReader;

public static class IDCardExtension
{
    public static void AddDisIdCardReader(this IServiceCollection services)
    {
        //依赖于DIS服务
        services.AddDisService();

        services.AddKeyedSingleton<IIdCardReader, IdCardMockReader>(IdCardConstants.MockKey);
        services.AddKeyedSingleton<IIdCardReader, IdCardReader>(IdCardConstants.RealKey);
    }
}