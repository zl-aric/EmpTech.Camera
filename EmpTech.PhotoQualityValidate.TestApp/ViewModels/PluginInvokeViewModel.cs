using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace EmpTech.PhotoQualityValidate.TestApp.ViewModels;

/// <summary>
/// 调用插件控件的 ViewModel。
/// 根据当前选中插件展示支持的检测方法列表，并通过 IServiceProvider 调用插件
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

    /// <summary>
    /// 可调用的方法列表
    /// </summary>
    public ObservableCollection<string> AvailableFuncs { get; } =
    [
        "ValidateAsync(质量检测)",
        "ForceThroughAsync(强制通过)",
        "ConfirmAsync(确认)"
    ];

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

        // 默认选中 ValidateAsync
        SelectedFunc = AvailableFuncs[0];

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

        // 生成 ValidateArgs 默认值的 JSON 模板
        var sb = new StringBuilder("{\n");
        var props = typeof(ValidateArgs).GetProperties(BindingFlags.Public | BindingFlags.Instance)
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
            var plugin = _serviceProvider.GetRequiredKeyedService<IPhotoQualityValidate>(_currentPluginKey);

            if (SelectedFunc is null || SelectedFunc.StartsWith("ValidateAsync"))
            {
                var args = JsonConvert.DeserializeObject<ValidateArgs>(ArgsJson);
                if (args is null)
                {
                    ResultText = "错误：无法解析 ValidateArgs 参数";
                    return;
                }
                var result = await plugin.ValidateAsync(args);
                ResultText = JsonConvert.SerializeObject(result, Formatting.Indented);
            }
            else if (SelectedFunc.StartsWith("ForceThroughAsync"))
            {
                var result = await plugin.ForceThroughAsync();
                ResultText = JsonConvert.SerializeObject(result, Formatting.Indented);
            }
            else if (SelectedFunc.StartsWith("ConfirmAsync"))
            {
                var result = await plugin.ConfirmAsync();
                ResultText = JsonConvert.SerializeObject(result, Formatting.Indented);
            }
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
