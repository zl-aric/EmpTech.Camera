using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.DisWebSocket;
using EmpTech.Camera.App.Settings.IdCard;
using EmpTech.Camera.App.Settings.WorkTime;
using EmpTech.Camera.App.ViewModels;
using EmpTech.Camera.Service.IDCard;

namespace EmpTech.Camera.App.Settings;

public partial class SettingViewModel : ViewModelBase
{
    public ObservableCollection<SettingMenuItem> MenuItems { get; private set; } = [];

    [ObservableProperty] private SettingMenuItem? selectedMenuItem;

    [ObservableProperty] private object? currentSettingPage;

    public SettingViewModel()
    {
        CacheEnable = false;
        InitMenuItems();
    }

    public SettingViewModel(
        IServiceProvider rootProvider,
        INavigationService navigationService,
        ILocalizationService localizationService)
        : base(navigationService, localizationService)
    {
        CacheEnable = false;
        InitMenuItems();
        ShowSpecicalButtons = false;
    }


    protected override void OnLocalizationChanged(object sender, CultureInfo culture)
    {
        base.OnLocalizationChanged(sender, culture);
        InitMenuItems(); // 重新初始化菜单项以更新文本
        ShowSpecicalButtons = false;
    }

    [RelayCommand]
    public void SelectItemChanged(SettingMenuItem item)
    {
        CurrentSettingPage = CreatePageControl(item);
    }

    [RelayCommand]
    public void Close()
    {
        this.NavigationService.NavigateTo<BusinessTypeSelectViewModel>();
    }

    private Control? CreatePageControl(SettingMenuItem item)
    {
        if (item?.PageViewModel == null)
            return null;

        // 1. 创建 ViewModel
        var viewModel = Activator.CreateInstance(item.PageViewModel);
        if (viewModel == null)
            return null;

        // 2. 根据命名约定找到 View 类型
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
        var items = new List<SettingMenuItem>
        {
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu.WorkTimeSetting"),
                PageViewModel = typeof(WorkTimeSettingModel),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu.DisWebSocketSetting"),
                PageViewModel = typeof(DisWebSocketSettingModel),
                Order = 2
            },
            new SettingMenuItem()
            {
            Title = GetLocalizedString("Menu.IdCardSetting"),
            PageViewModel = typeof(IdCardSettingModel),
            Order = 3
        }
        };

        MenuItems = new ObservableCollection<SettingMenuItem>(
            items.OrderBy(x => x.Order)
        );

        // 默认选中第一项
        SelectedMenuItem = MenuItems.FirstOrDefault();
    }
}