using Avalonia;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System;
using System.Diagnostics;

namespace EmpTech.Camera.App;

internal sealed class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // 1. 初始化 OpenTelemetry 追踪
        InitOpenTelemetry();

        // 2. 启动 Avalonia 应用
        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    private static void InitOpenTelemetry()
    {
        // 配置 Activity 默认使用 W3C TraceId 标准
        Activity.DefaultIdFormat = ActivityIdFormat.W3C;
        Activity.ForceDefaultIdFormat = true;

        // 创建 TracerProvider
        var tracerProvider = Sdk.CreateTracerProviderBuilder()
            .AddSource("Camera.*")  // 自定义追踪源
            .AddHttpClientInstrumentation()  // 自动追踪 HTTP 请求
            .AddConsoleExporter()  // 输出到控制台
            .SetResourceBuilder(ResourceBuilder.CreateDefault()
                .AddService("Camera.App"))
            .Build();

        // 确保程序退出时正确关闭 TracerProvider
        AppDomain.CurrentDomain.ProcessExit += (sender, eventArgs) =>
        {
            tracerProvider?.Dispose();
        };
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}