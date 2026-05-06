using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

/// <summary>
/// 设置弹框 ViewModel：将原 SettingViewModel 的导航式打开改为原生 Window 弹框。
/// 关闭按钮调用 Cancel() 即可关闭弹窗。
/// </summary>
public partial class SettingDialogModel : DialogModelBase
{
    private readonly ILocalizationService? _localizationService;
    private readonly IServiceProvider? _serviceProvider;

    public ObservableCollection<SettingMenuItem> MenuItems { get; private set; } = [];
    public ObservableCollection<SettingMenuItem> VisibleMenuItems { get; } = [];

    [ObservableProperty] private SettingMenuItem? selectedMenuItem;

    [ObservableProperty] private object? currentSettingPage;

    private SettingMenuItem? _currentContentMenuItem;
    private bool _isProcessingSelection;

    public SettingDialogModel(IServiceProvider provider)
    {
        _serviceProvider = provider;
        _localizationService = provider.GetRequiredService<ILocalizationService>();
        _localizationService.LanguageChanged += OnLocalizationChanged;
        InitMenuItems();
    }

    private void OnLocalizationChanged(object? sender, CultureInfo culture)
    {
        InitMenuItems();
    }

    [RelayCommand]
    public void SelectItemChanged(SettingMenuItem item)
    {
        if (_isProcessingSelection || item == null) return;
        _isProcessingSelection = true;
        try
        {
            if (item.IsGroupHeader)
            {
                item.IsExpanded = !item.IsExpanded;
                SyncVisibleMenuItems();

                // 恢复之前的内容页选中状态
                if (_currentContentMenuItem != null && VisibleMenuItems.Contains(_currentContentMenuItem))
                {
                    SelectedMenuItem = _currentContentMenuItem;
                }
                else
                {
                    var firstVisible = VisibleMenuItems.FirstOrDefault(x => !x.IsGroupHeader);
                    if (firstVisible != null)
                    {
                        _currentContentMenuItem = firstVisible;
                        SelectedMenuItem = firstVisible;
                        CurrentSettingPage = CreatePageControl(firstVisible);
                    }
                }

                return;
            }

            _currentContentMenuItem = item;
            CurrentSettingPage = CreatePageControl(item);
        }
        finally
        {
            _isProcessingSelection = false;
        }
    }

    [RelayCommand]
    public void Close()
    {
        Cancel();
    }

    private Control? CreatePageControl(SettingMenuItem item)
    {
        if (item?.PageViewModel == null)
            return null;

        object? viewModel = null;

        var constructors = item.PageViewModel.GetConstructors();
        var hasParameterlessConstructor = constructors.Any(c => c.GetParameters().Length == 0);
        var hasServiceProviderConstructor = constructors.Any(c =>
            c.GetParameters().Length == 1 &&
            c.GetParameters()[0].ParameterType == typeof(IServiceProvider));

        if (hasParameterlessConstructor)
        {
            viewModel = Activator.CreateInstance(item.PageViewModel);
        }
        else if (hasServiceProviderConstructor && _serviceProvider != null)
        {
            viewModel = ActivatorUtilities.CreateInstance(_serviceProvider, item.PageViewModel);
        }
        else
        {
            try
            {
                viewModel = Activator.CreateInstance(item.PageViewModel);
            }
            catch
            {
                return null;
            }
        }

        if (viewModel == null)
            return null;

        var vmName = item.PageViewModel.FullName!;
        var viewName = vmName.Replace("SettingModel", "Setting");
        var viewType = Type.GetType(viewName);

        Control? control = null;
        if (viewType != null)
        {
            control = (Control)Activator.CreateInstance(viewType)!;
        }

        if (control == null)
            return null;

        control.DataContext = viewModel;

        return control;
    }

    private void InitMenuItems()
    {
        var assembly = typeof(SettingDialogModel).Assembly;

        var menuTypes = assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && t.Name.EndsWith("SettingModel"))
            .Select(t => new
            {
                Type = t,
                Attr = t.GetCustomAttribute<MenuAttribute>()
            })
            .Where(x => x.Attr != null)
            .OrderBy(x => x.Attr!.Order)
            .ThenBy(x => x.Type.Name)
            .ToList();

        var items = new List<SettingMenuItem>();
        var seenGroups = new HashSet<string>();

        foreach (var entry in menuTypes)
        {
            var attr = entry.Attr!;
            var groupName = attr.GroupName;
            var title = !string.IsNullOrEmpty(attr.Name)
                ? _localizationService?.GetString("Menu." + attr.Name)
                : _localizationService?.GetString("Menu." + entry.Type.Name.Replace("SettingModel", "Setting")) ??
                  entry.Type.Name;

            if (!string.IsNullOrEmpty(groupName))
            {
                if (seenGroups.Add(groupName))
                {
                    items.Add(new SettingMenuItem
                    {
                        Title = groupName,
                        Order = attr.Order,
                        GroupName = groupName,
                        IsGroupHeader = true
                    });
                }
            }

            items.Add(new SettingMenuItem
            {
                Title = title,
                PageViewModel = entry.Type,
                Order = attr.Order,
                GroupName = groupName
            });
        }

        MenuItems = new ObservableCollection<SettingMenuItem>(items);

        // 初始化时全量填充 VisibleMenuItems
        VisibleMenuItems.Clear();
        foreach (var item in MenuItems)
        {
            if (item.IsGroupHeader || string.IsNullOrEmpty(item.GroupName))
            {
                VisibleMenuItems.Add(item);
            }
        }

        SelectedMenuItem = VisibleMenuItems.FirstOrDefault(x => !x.IsGroupHeader);
        _currentContentMenuItem = SelectedMenuItem;
        CurrentSettingPage = CreatePageControl(SelectedMenuItem!);
    }

    /// <summary>
    /// 增量同步 VisibleMenuItems：根据展开状态添加/移除子项，避免替换集合导致绑定重置。
    /// </summary>
    private void SyncVisibleMenuItems()
    {
        var expandedGroups = MenuItems
            .Where(x => x.IsGroupHeader && x.IsExpanded)
            .Select(x => x.GroupName)
            .ToHashSet();

        // 1. 移除不应可见的子项（倒序遍历安全移除）
        for (int i = VisibleMenuItems.Count - 1; i >= 0; i--)
        {
            var item = VisibleMenuItems[i];
            if (!item.IsGroupHeader
                && !string.IsNullOrEmpty(item.GroupName)
                && !expandedGroups.Contains(item.GroupName))
            {
                VisibleMenuItems.RemoveAt(i);
            }
        }

        // 2. 添加应可见但尚未在集合中的子项（保持 MenuItems 中的顺序）
        foreach (var item in MenuItems)
        {
            bool shouldBeVisible = item.IsGroupHeader
                                   || string.IsNullOrEmpty(item.GroupName)
                                   || expandedGroups.Contains(item.GroupName);

            if (shouldBeVisible && !VisibleMenuItems.Contains(item))
            {
                int insertIndex = FindInsertIndex(item);
                VisibleMenuItems.Insert(insertIndex, item);
            }
        }
    }

    /// <summary>
    /// 根据 MenuItems 中的顺序，找到 item 在 VisibleMenuItems 中的正确插入位置。
    /// </summary>
    private int FindInsertIndex(SettingMenuItem item)
    {
        int menuIndex = MenuItems.IndexOf(item);
        for (int i = menuIndex - 1; i >= 0; i--)
        {
            int visibleIndex = VisibleMenuItems.IndexOf(MenuItems[i]);
            if (visibleIndex >= 0)
            {
                return visibleIndex + 1;
            }
        }

        return 0;
    }
}