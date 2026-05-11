using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.QualityValidate.Bases;

namespace EmpTech.PhotoQualityValidate.TestApp.ViewModels;

/// <summary>
/// 插件选择控件的 ViewModel，负责扫描所有质检插件并暴露下拉列表数据
/// </summary>
public partial class PluginSelectorViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedMetadata))]
    private PluginItem? _selectedPlugin;

    public ObservableCollection<PluginItem> Plugins { get; } = new();

    public PluginMetadata? SelectedMetadata => SelectedPlugin?.Metadata;

    /// <summary>
    /// 当选中插件改变时触发，参数为插件名称（即 Key）
    /// </summary>
    public event Action<string?>? PluginChanged;

    public PluginSelectorViewModel()
    {
        LoadPlugins();
    }

    partial void OnSelectedPluginChanged(PluginItem? value)
    {
        PluginChanged?.Invoke(value?.Key);
    }

    private void LoadPlugins()
    {
        var pluginInterface = typeof(IPhotoQualityValidate);

        // 扫描 EmpTech.QualityValidate 程序集中所有插件
        var pluginTypes = pluginInterface.Assembly
            .GetTypes()
            .Where(t =>
                t is { IsAbstract: false, IsClass: true } &&
                pluginInterface.IsAssignableFrom(t) &&
                t.IsDefined(typeof(PluginMetadataAttribute), false))
            .ToList();

        foreach (var type in pluginTypes)
        {
            var attr = (PluginMetadataAttribute)type
                .GetCustomAttributes(typeof(PluginMetadataAttribute), false)
                .First();
            Plugins.Add(new PluginItem(attr.Name, attr.ToMetadata()));
        }

        SelectedPlugin = Plugins.FirstOrDefault();
    }
}

/// <summary>
/// 下拉框列表项，封装插件 Key 与元数据
/// </summary>
public record PluginItem(string Key, PluginMetadata Metadata)
{
    /// <summary>下拉框显示文本</summary>
    public string DisplayName => $"{Metadata.Name}  ({Metadata.Description})  v{Metadata.Version}";
}
