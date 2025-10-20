using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using System;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.Utils;
using EmpTech.Core;

namespace EmpTech.Camera.App.Settings;

public static class SettingServiceCollectionExtensions
{
    public static void AddAppSettings(this IServiceCollection services)
    {
        // 扫描所有 EmpTech.* 程序集
        var assemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.FullName?.StartsWith("EmpTech.") == true)
            .ToList();

        // 获取所有继承 BaseOption<T> 的类型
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
        var genericBase = typeof(BaseOption<>).MakeGenericType(optionType);
        var loadMethod = genericBase.GetMethod("LoadFromFile", BindingFlags.Public | BindingFlags.Static)
                         ?? throw new InvalidOperationException($"找不到 LoadFromFile 方法: {genericBase.FullName}");

        // 获取初始配置实例
        var optionInstance = loadMethod.Invoke(null, null)
                             ?? throw new InvalidOperationException($"LoadFromFile 返回 null: {genericBase.FullName}");

        var configFileProp = genericBase.GetProperty("ConfigFilePath", BindingFlags.Public | BindingFlags.Instance)
                             ?? throw new InvalidOperationException($"找不到 ConfigFilePath 属性: {genericBase.FullName}");
        var configFilePath = configFileProp.GetValue(optionInstance) as string ?? string.Empty;

        // 配置 Configure<T>(services, opt => CopyProperties)
        var configureMethodDef = typeof(OptionsServiceCollectionExtensions)
                                     .GetMethods(BindingFlags.Public | BindingFlags.Static)
                                     .FirstOrDefault(m =>
                                         m.Name == "Configure" &&
                                         m.IsGenericMethodDefinition &&
                                         m.GetParameters().Length == 2 &&
                                         m.GetParameters()[0].ParameterType == typeof(IServiceCollection) &&
                                         m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Action<>))
                                 ?? throw new InvalidOperationException("未找到 Configure<T>(IServiceCollection, Action<T>) 方法");

        var configureClosed = configureMethodDef.MakeGenericMethod(optionType);

        var actionType = typeof(Action<>).MakeGenericType(optionType);
        var optParam = Expression.Parameter(optionType, "opt");
        var loadedExpr = Expression.Call(loadMethod);
        var copyMethodGeneric = typeof(SettingServiceCollectionExtensions)
                                    .GetMethod(nameof(CopyProperties), BindingFlags.NonPublic | BindingFlags.Static)
                                    ?.MakeGenericMethod(optionType)
                                ?? throw new InvalidOperationException("找不到 CopyProperties 方法");

        var body = Expression.Call(null, copyMethodGeneric, optParam, loadedExpr);
        var lambda = Expression.Lambda(actionType, body, optParam).Compile();

        configureClosed.Invoke(null, new object[] { services, lambda });

        // 注册 IOptionsChangeTokenSource<T>
        var tokenSourceType = typeof(FileChangeTokenSource<>).MakeGenericType(optionType);
        var tokenSourceInstance = Activator.CreateInstance(tokenSourceType, configFilePath)
                                  ?? throw new InvalidOperationException($"无法创建 {tokenSourceType.FullName} 实例");
        services.AddSingleton(typeof(IOptionsChangeTokenSource<>).MakeGenericType(optionType), tokenSourceInstance);
    }

    private static void CopyProperties<T>(T target, T source)
    {
        if (target == null) throw new ArgumentNullException(nameof(target));
        if (source == null) return;

        foreach (var prop in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!prop.CanWrite) continue;
            var val = prop.GetValue(source);
            prop.SetValue(target, val);
        }
    }
}

// 文件更改令牌源
public class FileChangeTokenSource<T> : IOptionsChangeTokenSource<T>
    where T : BaseOption<T>, new()
{
    public string Name => Options.DefaultName;
    private readonly string _filePath;

    public FileChangeTokenSource(string filePath) => _filePath = filePath;

    public IChangeToken GetChangeToken() => new ConfigurationReloadToken(_filePath);
}

// 配置重载令牌实现
public class ConfigurationReloadToken : IChangeToken
{
    private readonly FileSystemWatcher? _watcher;
    private event Action? _changeCallback;

    private DateTime _lastChange = DateTime.MinValue;
    private const int DebounceMilliseconds = 200;

    public ConfigurationReloadToken(string filePath)
    {
        if (!File.Exists(filePath)) return;

        var directory = Path.GetDirectoryName(filePath);
        var fileName = Path.GetFileName(filePath);

        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory)) return;

        _watcher = new FileSystemWatcher(directory, fileName)
        {
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size,
            EnableRaisingEvents = true
        };

        _watcher.Changed += OnFileChanged;
    }

    private void OnFileChanged(object sender, FileSystemEventArgs e)
    {
        var now = DateTime.Now;
        if ((now - _lastChange).TotalMilliseconds < DebounceMilliseconds) return;
        _lastChange = now;

        _changeCallback?.Invoke();
    }

    public bool HasChanged => false; // IOptionsMonitor 不依赖
    public bool ActiveChangeCallbacks => true;

    public IDisposable RegisterChangeCallback(Action<object?> callback, object? state)
    {
        void wrapped() => callback(state);
        _changeCallback += wrapped;
        return new DisposableAction(() => _changeCallback -= wrapped);
    }

    private class DisposableAction : IDisposable
    {
        private readonly Action _action;
        public DisposableAction(Action action) => _action = action;
        public void Dispose() => _action();
    }
}
