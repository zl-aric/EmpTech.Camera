using System.Collections.ObjectModel;
using System.Reflection;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.PhotoStore.Bases;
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
    [ObservableProperty] private string _argsJson = "{}";
    [ObservableProperty] private string _resultText = "";
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string? _selectedFunc;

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

        // 生成默认 Args JSON 提示
        UpdateArgsTemplate();
    }

    private void UpdateArgsTemplate()
    {
        if (string.IsNullOrEmpty(_currentPluginKey))
        {
            ArgsJson = "{}";
            return;
        }

        // 生成 UploadArgs 默认值的 JSON 模板
        var sb = new StringBuilder("{\n");
        var props = typeof(UploadArgs).GetProperties(BindingFlags.Public | BindingFlags.Instance)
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
    private async Task UploadAsync()
    {
        if (string.IsNullOrEmpty(_currentPluginKey)) return;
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

            // 解析 UploadArgs 对象
            var uploadArgs = Newtonsoft.Json.JsonConvert.DeserializeObject<UploadArgs>(ArgsJson)
                ?? new UploadArgs { DocumentNo = "", PhotoType = "" };

            var result = await plugin.UploadAsync(uploadArgs);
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

    /// <summary>
    /// 根据 pluginKey 找到插件的元数据
    /// </summary>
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
