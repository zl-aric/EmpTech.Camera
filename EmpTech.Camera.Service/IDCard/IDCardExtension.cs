using EmpTech.Camera.Service.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.IDCard;

public static class IDCardExtension
{
    public static void AddIdCardReader(this IServiceCollection services)
    {
        services.AddKeyedSingleton<IIdCardReader, IdCardMockReader>(IdCardConstants.MockKey);
        services.AddKeyedSingleton<IIdCardReader, IdCardReader>(IdCardConstants.RealKey);
    }
}