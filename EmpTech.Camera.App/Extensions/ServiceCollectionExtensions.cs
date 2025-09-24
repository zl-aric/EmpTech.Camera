using Avalonia.Controls;
using EmpTech.Camera.App.ViewModels;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Data.Extensions;
using EmpTech.Camera.Service.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.IO;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.GlobalException;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings;

namespace EmpTech.Camera.App.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddEmpServices(this IServiceCollection collection)
        {
            if (!Design.IsDesignMode)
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
            }
            else
            {
                // 在设计模式下，使用默认配置
                var basePath = AppContext.BaseDirectory;
                // 1. 加载 appsettings.json
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(basePath)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                Log.Logger = new LoggerConfiguration()
                    .ReadFrom.Configuration(configuration)
                    .CreateLogger();

                // 注册 IConfiguration
                collection.AddSingleton<IConfiguration>(configuration);
            }

            //注册配置文件
            collection.AddAppSettings();
            
            collection.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(dispose: true));

            //添加导航服务
            collection.AddSingleton<INavigationService, NavigationService>();

            collection.AddSingleton<IDialogService, OverlayDialogService>();

            //添加多语言服务
            collection.AddLocalization();
            //添加语音播报服务
            collection.AddAudio();

            // 添加异常处理服务
            collection.AddSingleton<IEnhancedExceptionHandlingService, EnhancedExceptionHandlingService>();
            collection.AddSingleton<IExceptionInfoService, ExceptionInfoService>();
            
            // 注册数据层服务
            collection.AddDatabaseModule();

            // 注册服务层服务
            collection.AddServiceModule();

            // 批量注册ViewModel
            collection.Scan(scan => scan
                .FromAssembliesOf(typeof(ViewModelBase))
                .AddClasses(classes => classes.AssignableTo<ViewModelBase>()).AsSelf().WithTransientLifetime());
            
            collection.Scan(scan => scan
                .FromAssembliesOf(typeof(DialogModelBase))
                .AddClasses(classes => classes.AssignableTo<DialogModelBase>()).AsSelf().WithTransientLifetime());
        }
    }
}