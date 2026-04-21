using System.Reflection;
using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EmpTech.QualityValidate;

/// <summary>
/// 照片质量检测插件服务注册扩展方法
/// </summary>
public static class PhotoQualityValidateExtension
{
    /// <summary>
    /// 自动扫描当前程序集中所有标注了 [PluginMetadata] 且实现了 <see cref="IPhotoQualityValidate"/> 的类，
    /// 自动按 Key 完成配置（含热更新）和服务注册。
    /// <para>使用示例：services.GetRequiredKeyedService&lt;IPhotoQualityValidate&gt;("XD")</para>
    /// </summary>
    public static IServiceCollection AddPhotoQualityValidate(this IServiceCollection services)
    {
        services.AddHttpClient();

        var pluginInterface = typeof(IPhotoQualityValidate);
        var optionsMonitorDef = typeof(IOptionsMonitor<>);

        // 扫描当前程序集中所有符合条件的插件类型
        var pluginTypes = typeof(PhotoQualityValidateExtension).Assembly
            .GetTypes()
            .Where(t =>
                t is { IsAbstract: false, IsClass: true } &&
                pluginInterface.IsAssignableFrom(t) &&
                t.IsDefined(typeof(PluginMetadataAttribute), false))
            .ToList();

        foreach (var serviceType in pluginTypes)
        {
            // 从 [PluginMetadata] 读取注册 Key
            var attr = (PluginMetadataAttribute)serviceType
                .GetCustomAttributes(typeof(PluginMetadataAttribute), false)
                .First();
            var key = attr.Name;

            // 从构造函数参数中找出 IOptionsMonitor<TOption> 的 TOption 类型
            var optionType = serviceType
                .GetConstructors()
                .SelectMany(c => c.GetParameters())
                .Select(p => p.ParameterType)
                .Where(t => t.IsGenericType &&
                            t.GetGenericTypeDefinition() == optionsMonitorDef)
                .Select(t => t.GetGenericArguments()[0])
                .FirstOrDefault(t => t.IsSubclassOf(typeof(BaseOption<>).MakeGenericType(t)));

            if (optionType is not null)
            {
                // 复用 OptionExtension.RegisterOption 完成配置加载 + 热更新监听
                OptionExtension.RegisterOption(services, optionType);
            }

            // services.AddKeyedSingleton<IPhotoQualityValidate, TService>(key)
            var addKeyedMethod = typeof(ServiceCollectionServiceExtensions)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m =>
                    m.Name == "AddKeyedSingleton" &&
                    m.IsGenericMethodDefinition &&
                    m.GetGenericArguments().Length == 2 &&
                    m.GetParameters().Length == 2 &&
                    m.GetParameters()[1].ParameterType == typeof(object));

            addKeyedMethod
                .MakeGenericMethod(pluginInterface, serviceType)
                .Invoke(null, [services, key]);
        }

        return services;
    }
}
