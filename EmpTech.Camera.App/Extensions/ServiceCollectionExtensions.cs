using CommunityToolkit.Mvvm.Messaging;
using EmpTech.Camera.App.Trace;
using EmpTech.Camera.App.ViewModels;
using EmpTech.Camera.Data.Extensions;
using EmpTech.Camera.Service.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Enrichers.OpenTelemetry;
using System.Diagnostics;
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


            Log.Logger = new LoggerConfiguration()
                        .ReadFrom.Configuration(configuration)
                        .CreateLogger();

            // 注册 IConfiguration
            collection.AddSingleton<IConfiguration>(configuration);

            collection.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(dispose: true));

            // 注册数据层服务
            collection.AddDatabaseModule();

            // 注册服务层服务
            collection.AddServiceModule();

            // CommunityToolkit 默认实现
            var messenger = new WeakReferenceMessenger(); 
            var tracedMessenger = new TracedMessenger(WeakReferenceMessenger.Default);

            collection.AddSingleton<IMessenger>(tracedMessenger);

            // 批量注册ViewModel
            collection.Scan(scan => scan
                    .FromAssembliesOf(typeof(ViewModelBase))
                    .AddClasses(classes => classes.AssignableTo<ViewModelBase>()).AsSelf().WithTransientLifetime());
        }
    }
}
