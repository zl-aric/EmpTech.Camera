using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using System;
using System.IO;
using EmpTech.Camera.App.Settings.Print;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.App.Settings.WorkTime;
using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.IDCard;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Settings;

public static class SettingServiceCollectionExtensions
{
    public static void AddAppSettings(this IServiceCollection services)
    {
        // 注册 WorkTimeOption
        services.Configure<WorkTimeOption>(options =>
        {
            var option = WorkTimeOption.LoadFromFile();
            options.Enable = option.Enable;
            options.Periods = option.Periods;
        });

        // 注册 DisWebSocketOption
        services.Configure<DisWebSocketOption>(options =>
        {
            var option = DisWebSocketOption.LoadFromFile();
            options.BufferSize = option.BufferSize;
            options.DisAddress = option.DisAddress;
            options.RetryDelayMs = option.RetryDelayMs;
            options.TimeoutMarginMs = option.TimeoutMarginMs;
        });

        // 注册 IdCardOption
        services.Configure<IdCardOption>(options =>
        {
            var option = IdCardOption.LoadFromFile();
            options.MockTime = option.MockTime;
            options.Runtime = option.Runtime;
            options.Retryable = option.Retryable;
            options.RetryTimes = option.RetryTimes;
        });

        // 注册 TakePhotoOption
        services.Configure<TakePhotoOption>(options =>
        {
            var option = TakePhotoOption.LoadFromFile();
            options.AutoSelectPhotoTime = option.AutoSelectPhotoTime;
            options.ShowReTakeButton = option.ShowReTakeButton;
            options.TipReadTime = option.TipReadTime;
            options.ForcepassEnable = option.ForcepassEnable;
        });

        // 注册 TakePhotoOption
        services.Configure<PrintOption>(options =>
        {
            var option = PrintOption.LoadFromFile();
            options.ChargeOrNot = option.ChargeOrNot;
            options.NeedAdminConfirm = option.NeedAdminConfirm;
            options.PhotoPrintEnabled = option.PhotoPrintEnabled;
        });

        services.AddSingleton<IOptionsChangeTokenSource<WorkTimeOption>>(provider =>
            new FileChangeTokenSource<WorkTimeOption>(
                WorkTimeOption.LoadFromFile().ConfigFilePath));

        services.AddSingleton<IOptionsChangeTokenSource<IdCardOption>>(provider =>
            new FileChangeTokenSource<IdCardOption>(
                IdCardOption.LoadFromFile().ConfigFilePath));

        services.AddSingleton<IOptionsChangeTokenSource<DisWebSocketOption>>(provider =>
            new FileChangeTokenSource<DisWebSocketOption>(
                DisWebSocketOption.LoadFromFile().ConfigFilePath));

        services.AddSingleton<IOptionsChangeTokenSource<TakePhotoOption>>(provider =>
            new FileChangeTokenSource<TakePhotoOption>(
                TakePhotoOption.LoadFromFile().ConfigFilePath));

        services.AddSingleton<IOptionsChangeTokenSource<PrintOption>>(provider =>
            new FileChangeTokenSource<PrintOption>(
                PrintOption.LoadFromFile().ConfigFilePath));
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