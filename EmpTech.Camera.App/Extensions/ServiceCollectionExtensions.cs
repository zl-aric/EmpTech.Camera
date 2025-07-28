using EmpTech.Camera.App.ViewModels;
using EmpTech.Camera.Data.Extensions;
using EmpTech.Camera.Service.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;

namespace EmpTech.Camera.App.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddEmpServices(this IServiceCollection collection)
        {
            // 1. 加载 appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // 注册 IConfiguration
            collection.AddSingleton<IConfiguration>(configuration);

            // 注册数据层服务
            collection.AddDatabaseModule();

            // 注册服务层服务
            collection.AddServiceModule();

            // 批量注册ViewModel
            collection.Scan(scan => scan
                    .FromAssembliesOf(typeof(ViewModelBase))
                    .AddClasses(classes => classes.AssignableTo<ViewModelBase>()).AsSelf().WithTransientLifetime());
        }
    }
}
