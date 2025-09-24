using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using System;
using System.IO;
using EmpTech.Camera.App.Settings.WorkTime;
using EmpTech.Camera.App.Settings.BusinessType;
using EmpTech.Camera.App.Settings.IdentityAuth;

namespace EmpTech.Camera.App.Settings;

public static class SettingServiceCollectionExtensions
{
    public static void AddAppSettings(this IServiceCollection services)
    {
        // 注册 WorkTimeOption
        services.Configure<WorkTimeOption>(options =>
        {
            var workTimeOption = WorkTimeOption.LoadFromFile();
            options.Enable = workTimeOption.Enable;
            options.Periods = workTimeOption.Periods;
            options.ConfigFilePath = workTimeOption.ConfigFilePath;
        });
        
        // 注册 BusinessTypeOption
        services.Configure<BusinessTypeOption>(options =>
        {
            var businessTypeOption = BusinessTypeOption.LoadFromFile();
            options.Types = businessTypeOption.Types;
            options.ConfigFilePath = businessTypeOption.ConfigFilePath;
        });
        
        // 注册 IdentityAuthOption
        services.Configure<IdentityAuthOption>(options =>
        {
            var identityAuthOption = IdentityAuthOption.LoadFromFile();
            options.AuthMethods = identityAuthOption.AuthMethods;
            options.RequireBiometric = identityAuthOption.RequireBiometric;
            options.ConfigFilePath = identityAuthOption.ConfigFilePath;
        });
        
        // 添加文件监视器以实现热重载
        services.AddSingleton<IOptionsChangeTokenSource<WorkTimeOption>>(provider =>
            new FileChangeTokenSource<WorkTimeOption>(
                WorkTimeOption.LoadFromFile().ConfigFilePath));
                
        services.AddSingleton<IOptionsChangeTokenSource<BusinessTypeOption>>(provider =>
            new FileChangeTokenSource<BusinessTypeOption>(
                BusinessTypeOption.LoadFromFile().ConfigFilePath));
                
        services.AddSingleton<IOptionsChangeTokenSource<IdentityAuthOption>>(provider =>
            new FileChangeTokenSource<IdentityAuthOption>(
                IdentityAuthOption.LoadFromFile().ConfigFilePath));
    }
    
    // 提供一个方法来更新配置并保存到文件
    public static void UpdateAndSaveWorkTimeOption(this IServiceCollection services, WorkTimeOption updatedOption)
    {
        updatedOption.SaveToFile();
    }
    
    public static void UpdateAndSaveBusinessTypeOption(this IServiceCollection services, BusinessTypeOption updatedOption)
    {
        updatedOption.SaveToFile();
    }
    
    public static void UpdateAndSaveIdentityAuthOption(this IServiceCollection services, IdentityAuthOption updatedOption)
    {
        updatedOption.SaveToFile();
    }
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