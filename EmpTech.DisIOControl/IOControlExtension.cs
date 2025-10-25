using EmpTech.DisService;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.DisIOControl
{
    public static class IOControlExtension
    {
        public static void AddDisIOControl(this IServiceCollection services)
        {
            //依赖于DIS服务
            services.AddDisService();

            services.AddKeyedSingleton<IIOControl, IOMockControl>(IOControlConstants.MockKey);
            services.AddKeyedSingleton<IIOControl, IOControl>(IOControlConstants.RealKey);
        }
    }
}
