using System.Collections.ObjectModel;
using System.Reflection;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.PhotoStore.Control.ViewModels;

/// <summary>
/// 调用插件控件的 ViewModel。
/// 根据当前选中插件展示支持的 Func 列表，并通过 IServiceProvider 调用插件
/// </summary>
public partial class PluginInvokeViewModel : ViewModelBase
{
    private IServiceProvider? _serviceProvider;
    private string? _currentPluginKey;

    [ObservableProperty] private string _pluginName = "";
    [ObservableProperty] private bool _hasPlugin;
    [ObservableProperty] private string _selectedFunc = "";
    [ObservableProperty] private string _argsJson = "{}";
    [ObservableProperty] private string _resultText = "";
    [ObservableProperty] private bool _isBusy;

    public ObservableCollection<string> SupportedFunctions { get; } = new();

    /// <summary>
    /// 由宿主在启动时注入 ServiceProvider，使控件能够从 DI 容器解析插件实例
    /// </summary>
    public void SetServiceProvider(IServiceProvider provider)
    {
        _serviceProvider = provider;
    }

    /// <summary>
    /// 切换当前插件
    /// </summary>
    public void LoadPlugin(string? pluginKey)
    {
        SupportedFunctions.Clear();
        ResultText = "";

        if (string.IsNullOrEmpty(pluginKey))
        {
            HasPlugin = false;
            PluginName = "";
            _currentPluginKey = null;
            return;
        }

        _currentPluginKey = pluginKey;
        PluginName = pluginKey;
        HasPlugin = true;

        // 读取插件元数据里的 Functions
        var metadata = GetMetadata(pluginKey);
        if (metadata is not null)
        {
            foreach (var f in metadata.Functions)
                SupportedFunctions.Add(f);
        }

        SelectedFunc = SupportedFunctions.FirstOrDefault() ?? "";
        // 为选中的 Func 生成默认 Args JSON 提示
        UpdateArgsTemplate();
    }

    partial void OnSelectedFuncChanged(string value) => UpdateArgsTemplate();

    private void UpdateArgsTemplate()
    {
        if (string.IsNullOrEmpty(_currentPluginKey) || string.IsNullOrEmpty(SelectedFunc))
        {
            ArgsJson = "{}";
            return;
        }

        var argsType = ResolveArgsType(_currentPluginKey, SelectedFunc);
        if (argsType is null)
        {
            ArgsJson = "{}";
            return;
        }

        // 生成带默认值的 JSON 模板
        var sb = new StringBuilder("{\n");
        var props = argsType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.CanWrite)
            .ToList();
        for (var i = 0; i < props.Count; i++)
        {
            var prop = props[i];
            var sample = GetSampleValue(prop.PropertyType);
            sb.Append($"  \"{prop.Name}\": {sample}");
            if (i < props.Count - 1) sb.Append(',');
            sb.AppendLine();
        }

        sb.Append('}');
        ArgsJson = sb.ToString();
    }

    [RelayCommand]
    private async Task InvokeAsync()
    {
        if (string.IsNullOrEmpty(_currentPluginKey) || string.IsNullOrEmpty(SelectedFunc)) return;
        if (_serviceProvider is null)
        {
            ResultText = "错误：未设置 ServiceProvider，请先调用 SetServiceProvider()";
            return;
        }

        IsBusy = true;
        ResultText = "调用中...";
        try
        {
            var plugin = _serviceProvider.GetRequiredKeyedService<IPhotoStorePlugin>(_currentPluginKey);

            // 解析 Args 对象
            var argsType = ResolveArgsType(_currentPluginKey, SelectedFunc);
            object? args = null;
            if (argsType is not null && ArgsJson.Trim() != "{}" && !string.IsNullOrWhiteSpace(ArgsJson))
            {
                args = Newtonsoft.Json.JsonConvert.DeserializeObject(ArgsJson, argsType);
            }
            else if (SelectedFunc == PluginConstants.ConfirmPhotoFunc ||
                     SelectedFunc == PluginConstants.ManagerUploadFunc)
            {
                // 这两个 func 接收 string 参数
                args = ArgsJson.Trim().Trim('"');
            }

            var result = await plugin.InvokeAsync(SelectedFunc, args!);
            ResultText = result.Successed
                ? $"成功\n消息：{result.ErrorMessage}"
                : $"失败\n消息：{result.ErrorMessage}";
        }
        catch (Exception ex)
        {
            ResultText = $"调用异常：{ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static PluginMetadata? GetMetadata(string pluginKey)
    {
        var pluginInterface = typeof(IPhotoStorePlugin);
        var type = pluginInterface.Assembly.GetTypes()
            .FirstOrDefault(t =>
                t is { IsAbstract: false, IsClass: true } &&
                pluginInterface.IsAssignableFrom(t) &&
                t.IsDefined(typeof(PluginMetadataAttribute), false) &&
                ((PluginMetadataAttribute)t.GetCustomAttribute(typeof(PluginMetadataAttribute))!).Name == pluginKey);

        if (type is null) return null;
        var attr = (PluginMetadataAttribute)type.GetCustomAttribute(typeof(PluginMetadataAttribute))!;
        return attr.ToMetadata();
    }

    /// <summary>
    /// 根据 pluginKey 和 funcName 推断 InvokeAsync 第二个参数 args 的具体类型
    /// （约定：对应方法形如 XxxAsync(XxxArgs? args)）
    /// </summary>
    private static Type? ResolveArgsType(string pluginKey, string funcName)
    {
        var pluginInterface = typeof(IPhotoStorePlugin);
        var pluginType = pluginInterface.Assembly.GetTypes()
            .FirstOrDefault(t =>
                t is { IsAbstract: false, IsClass: true } &&
                pluginInterface.IsAssignableFrom(t) &&
                t.IsDefined(typeof(PluginMetadataAttribute), false) &&
                ((PluginMetadataAttribute)t.GetCustomAttribute(typeof(PluginMetadataAttribute))!).Name == pluginKey);

        if (pluginType is null) return null;

        // 根据约定推断：UploadPhoto → UploadPhotoArgs、QueryPhoto → QueryPhotoArgs 等
        var argsTypeName = funcName + "Args";
        return pluginType.Assembly.GetTypes()
            .FirstOrDefault(t => t.Name == argsTypeName && t.Namespace?.StartsWith(pluginType.Namespace!) == true);
    }

    private static string GetSampleValue(Type t)
    {
        var underlying = Nullable.GetUnderlyingType(t) ?? t;
        if (underlying == typeof(string)) return "\"\"";
        if (underlying == typeof(bool)) return "false";
        if (underlying == typeof(int) || underlying == typeof(long)) return "0";
        if (underlying == typeof(double) || underlying == typeof(float)) return "0.0";
        return "null";
    }
}
