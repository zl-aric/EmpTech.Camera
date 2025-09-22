using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using EmpTech.Camera.App.Extensions;
using EmpTech.Camera.App.ViewModels;
using EmpTech.Camera.App.Views;
using EmpTech.Camera.Data.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using EmpTech.Camera.App.GlobalException;

namespace EmpTech.Camera.App;

public partial class App : Application
{
    public static IServiceProvider? Services { get; private set; }
    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        collection.AddEmpServices();

        var serviceProvider = collection.BuildServiceProvider();
        Services = serviceProvider;
    
        // // 初始化全局异常处理 - 移到服务提供者创建之后
        // Dispatcher.UIThread.UnhandledException += GlobalExceptionHandler.HanDispatcherUnhandledException;
        // AppDomain.CurrentDomain.UnhandledException += GlobalExceptionHandler.HandleUnhandledException;
        // TaskScheduler.UnobservedTaskException += GlobalExceptionHandler.HandleUnobservedTaskException;
        //
        if (!Design.IsDesignMode)
            serviceProvider.Mirate();

        var vm = serviceProvider.GetRequiredService<MainWindowViewModel>();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Avoid duplicate validations from both Avalonia and the CommunityToolkit.
            // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
            DisableAvaloniaDataAnnotationValidation();

            desktop.MainWindow = new MianWindowView()
            {
                DataContext = vm
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}