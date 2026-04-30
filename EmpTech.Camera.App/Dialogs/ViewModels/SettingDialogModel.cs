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

    [ObservableProperty] private SettingMenuItem? selectedMenuItem;

    [ObservableProperty] private object? currentSettingPage;
    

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
        if (item.IsGroupHeader)
            return;
        CurrentSettingPage = CreatePageControl(item);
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
                ? attr.Name
                : _localizationService?.GetString("Menu." + entry.Type.Name.Replace("SettingModel", "Setting")) ?? entry.Type.Name;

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

        SelectedMenuItem = MenuItems.FirstOrDefault(x => !x.IsGroupHeader);
        CurrentSettingPage = CreatePageControl(SelectedMenuItem!);
    }
}
