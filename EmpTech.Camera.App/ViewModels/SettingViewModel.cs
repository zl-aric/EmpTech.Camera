﻿﻿using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Services.Localization;
using OpenTelemetry.Resources;

namespace EmpTech.Camera.App.ViewModels;

public partial class SettingViewModel : ViewModelBase
{
    public ObservableCollection<SettingMenuItem> MenuItems { get; private set; } = [];

    [ObservableProperty] private SettingMenuItem? selectedMenuItem;

    [ObservableProperty] private object? currentSettingPage;

    public SettingViewModel()
    {
        InitMenuItems();
    }

    public SettingViewModel(INavigationService navigationService, ILanguageService languageService) : base(navigationService, languageService)
    {
        InitMenuItems();
    }

    protected override void OnLanguageChanged(object sender, CultureInfo culture)
    {
        base.OnLanguageChanged(sender, culture);
        InitMenuItems(); // 重新初始化菜单项以更新文本
    }

    private void InitMenuItems()
    {
        var items = new List<SettingMenuItem>
        {
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_WorkTimeSetting"),
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_BusinessTypeSetting"),
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_IdentityAuthSetting"),
                PageViewModel = new object(),
                Order = 3
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_WorkTimeSetting"),
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_BusinessTypeSetting"),
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_IdentityAuthSetting"),
                PageViewModel = new object(),
                Order = 3
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_WorkTimeSetting"),
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_BusinessTypeSetting"),
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_IdentityAuthSetting"),
                PageViewModel = new object(),
                Order = 3
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_WorkTimeSetting"),
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_BusinessTypeSetting"),
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_IdentityAuthSetting"),
                PageViewModel = new object(),
                Order = 3
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_WorkTimeSetting"),
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_BusinessTypeSetting"),
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_IdentityAuthSetting"),
                PageViewModel = new object(),
                Order = 3
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_WorkTimeSetting"),
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_BusinessTypeSetting"),
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = GetLocalizedString("Menu_IdentityAuthSetting"),
                PageViewModel = new object(),
                Order = 3
            }
        };

        MenuItems = new ObservableCollection<SettingMenuItem>(
            items.OrderBy(x => x.Order)
        );

        // 默认选中第一项
        SelectedMenuItem = MenuItems.FirstOrDefault();
        CurrentSettingPage = SelectedMenuItem?.PageViewModel;
    }
}