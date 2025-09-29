using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using System;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using EmpTech.Camera.App.Settings.Print;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.App.Settings.WorkTime;
using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.IDCard;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Settings;

public static class SettingServiceCollectionExtensions
{
    // public static void AddAppSettings(this IServiceCollection services)
    // {
    //     // 注册 WorkTimeOption
    //     services.Configure<WorkTimeOption>(options =>
    //     {
    //         var option = WorkTimeOption.LoadFromFile();
    //         options.Enable = option.Enable;
    //         options.Periods = option.Periods;
    //     });
    //
   

    //     services.AddSingleton<IOptionsChangeTokenSource<WorkTimeOption>>(provider =>
    //         new FileChangeTokenSource<WorkTimeOption>(
    //             WorkTimeOption.LoadFromFile().ConfigFilePath));
    // }

    public static void AddAppSettings(this IServiceCollection services)
    {
        // 扫描所有 EmpTech.* 程序集
        var assemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.FullName?.StartsWith("EmpTech.") == true)
            .ToList();

        // 获取所有继承自 BaseOption<T> 的类型
        var optionTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t =>
                t is { IsAbstract: false, BaseType.IsGenericType: true } &&
                t.BaseType.GetGenericTypeDefinition() == typeof(BaseOption<>))
            .ToList();

        foreach (var optionType in optionTypes)
        {
            RegisterOption(services, optionType);
        }
    }

    private static void RegisterOption(IServiceCollection services, Type optionType)
    {
        // 1. 获取 BaseOption<ThisOption> 并拿到 LoadFromFile
        var genericBase = typeof(BaseOption<>).MakeGenericType(optionType);
        var loadMethod = genericBase.GetMethod("LoadFromFile", BindingFlags.Public | BindingFlags.Static)
                         ?? throw new InvalidOperationException($"找不到 LoadFromFile 方法: {genericBase.FullName}");

        // 调用 LoadFromFile() 获取实例（用于读取 ConfigFilePath）
        var optionInstance = loadMethod.Invoke(null, null)
                             ?? throw new InvalidOperationException($"LoadFromFile 返回 null: {genericBase.FullName}");

        // 2. 从泛型基类上读取 ConfigFilePath 属性
        var configFileProp = genericBase.GetProperty("ConfigFilePath", BindingFlags.Public | BindingFlags.Instance)
                             ?? throw new InvalidOperationException($"找不到 ConfigFilePath 属性: {genericBase.FullName}");
        var configFilePath = configFileProp.GetValue(optionInstance) as string ?? string.Empty;

        // 3. 找到正确的 Configure<T>(IServiceCollection, Action<T>) 重载并闭合泛型
        var configureMethodDef = typeof(OptionsServiceCollectionExtensions)
                                     .GetMethods(BindingFlags.Public | BindingFlags.Static)
                                     .FirstOrDefault(m =>
                                         m is { Name: "Configure", IsGenericMethodDefinition: true }
                                         && m.GetParameters().Length == 2
                                         && m.GetParameters()[0].ParameterType == typeof(IServiceCollection)
                                         && m.GetParameters()[1].ParameterType.IsGenericType
                                         && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() ==
                                         typeof(Action<>))
                                 ?? throw new InvalidOperationException(
                                     "未找到 Configure<T>(IServiceCollection, Action<T>) 方法。");


        var configureClosed = configureMethodDef.MakeGenericMethod(optionType);

        // 4. 用 Expression 创建 Action<T>： opt => CopyProperties<T>(opt, BaseOption<T>.LoadFromFile())
        var actionType = typeof(Action<>).MakeGenericType(optionType);
        var optParam = Expression.Parameter(optionType, "opt");
        var loadedExpr = Expression.Call(loadMethod); // 调用 BaseOption<T>.LoadFromFile()
        var copyMethodGeneric = typeof(SettingServiceCollectionExtensions)
                                    .GetMethod(nameof(CopyProperties), BindingFlags.NonPublic | BindingFlags.Static)
                                    ?.MakeGenericMethod(optionType)
                                ?? throw new InvalidOperationException("找不到 CopyProperties 方法");

        var body = Expression.Call(null, copyMethodGeneric, optParam, loadedExpr);
        var lambda = Expression.Lambda(actionType, body, optParam).Compile();

        // 5. 调用 Configure<T>(services, action)
        configureClosed.Invoke(null, [services, lambda]);

        // 6. 注册 IOptionsChangeTokenSource<T>
        var tokenSourceType = typeof(FileChangeTokenSource<>).MakeGenericType(optionType);
        var tokenSourceInstance = Activator.CreateInstance(tokenSourceType, configFilePath)
                                  ?? throw new InvalidOperationException($"无法创建 {tokenSourceType.FullName} 实例");

        services.AddSingleton(typeof(IOptionsChangeTokenSource<>).MakeGenericType(optionType), tokenSourceInstance);
    }

    // 复制属性的通用方法（非常简单、易于调试）
    private static void CopyProperties<T>(T target, T source)
    {
        if (target == null) throw new ArgumentNullException(nameof(target));
        if (source == null) return; // 没有加载到配置则不复制

        foreach (var prop in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!prop.CanWrite) continue;
            var val = prop.GetValue(source);
            prop.SetValue(target, val);
        }
    }

    // // 用于复制属性值
    // private static void ApplyOptionValues<T>(T target) where T : BaseOption<T>, new()
    // {
    //     var loaded = BaseOption<T>.LoadFromFile();
    //     foreach (var prop in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
    //     {
    //         if (!prop.CanWrite) continue;
    //         prop.SetValue(target, prop.GetValue(loaded));
    //     }
    // }
}

// 文件更改令牌源实现
public class FileChangeTokenSource<T>(string filePath) : IOptionsChangeTokenSource<T>
    where T : BaseOption<T>, new()
{
    public string Name => Options.DefaultName;

    public IChangeToken GetChangeToken()
    {
        return new ConfigurationReloadToken(filePath);
    }
}

// 配置重载令牌实现
public class ConfigurationReloadToken : IChangeToken
{
    private readonly FileSystemWatcher? _watcher;
    private bool _hasChanged;
    private event Action? _changeCallback;

    public ConfigurationReloadToken(string filePath)
    {
        _hasChanged = false;

        if (!File.Exists(filePath)) return;
        var directory = Path.GetDirectoryName(filePath);
        var fileName = Path.GetFileName(filePath);

        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory)) return;
        _watcher = new FileSystemWatcher(directory, fileName);
        _watcher.Changed += OnFileChanged;
        _watcher.EnableRaisingEvents = true;
    }

    public bool HasChanged => _hasChanged;

    public bool ActiveChangeCallbacks => true;

    public IDisposable RegisterChangeCallback(Action<object?> callback, object? state)
    {
        _changeCallback += () => callback(state);
        return null;
    }

    private void OnFileChanged(object sender, FileSystemEventArgs e)
    {
        _hasChanged = true;
        _changeCallback?.Invoke();
    }
}