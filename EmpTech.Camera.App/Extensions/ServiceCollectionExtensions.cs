using Avalonia.Controls;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.ViewModels;
using EmpTech.Camera.Data.Extensions;
using EmpTech.Camera.Service.Extensions;
using EmpTech.Core.Option;
using EmpTech.DisIDCardReader;
using EmpTech.DisIOControl;
using EmpTech.DisPhotoCapture;
using EmpTech.DisService;
using EmpTech.HXWebService;
using EmpTech.Printer.DisA4Print;
using EmpTech.Printer.DisPhotoPrint;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.IO;
using EmpTech.Audio;
using EmpTech.DisOCRReader;
using EmpTech.LicenseVerification.Extensions;
using EmpTech.PhotoStore;
using EmpTech.Printer.DisEntrySlipPrint;
using EmpTech.QualityValidate;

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

            collection.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(dispose: true));

            //添加多语言服务
            collection.AddLocalization();
            //添加语音播报服务
            collection.AddAudio();
            //添加授权服务
            collection.AddLicenseVerification();
            //添加导航服务
            collection.AddSingleton<INavigationService, NavigationService>();

            collection.AddSingleton<IDialogService, OverlayDialogService>();

            //注册配置文件
            collection.AddAutoOptions();
            //添加外设服务
            collection.AddDisService();
            collection.AddDisIOControl();
            collection.AddDisIdCardReader();
            collection.AddDisOCRReader();
            collection.AddPhotoCapture();
            collection.AddHXWebService();
            collection.AddA4Printer();
            collection.AddEntrySlipPrinter();
            collection.AddPhotoPrinter();
            collection.AddPhotoStore();
            collection.AddPhotoQualityValidate();
            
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