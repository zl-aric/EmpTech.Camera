using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Service.Logic;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddServiceModule(this IServiceCollection collection)
        {
            collection.Scan(scan => scan
                    .FromAssembliesOf(typeof(ServiceCollectionExtensions))
                    .AddClasses(classes => classes.AssignableTo<ISingletonService>()).AsSelf().WithSingletonLifetime()
                    .AddClasses(classes => classes.AssignableTo<ITransientService>()).AsSelf().WithTransientLifetime()
                    .AddClasses(classes => classes.AssignableTo<IScopedService>()).AsSelf().WithScopedLifetime());
        }
    }
}