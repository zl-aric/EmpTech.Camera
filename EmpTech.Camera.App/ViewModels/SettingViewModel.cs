using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Lang;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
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

    public SettingViewModel(INavigationService navigationService) : base(navigationService)
    {
        InitMenuItems();
    }

    private void InitMenuItems()
    {
        var items = new List<SettingMenuItem>
        {
            new SettingMenuItem()
            {
                Title = Resources.Menu_WorkTimeSetting,
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_BusinessTypeSetting,
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_IdentityAuthSetting,
                PageViewModel = new object(),
                Order = 3
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_WorkTimeSetting,
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_BusinessTypeSetting,
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_IdentityAuthSetting,
                PageViewModel = new object(),
                Order = 3
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_WorkTimeSetting,
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_BusinessTypeSetting,
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_IdentityAuthSetting,
                PageViewModel = new object(),
                Order = 3
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_WorkTimeSetting,
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_BusinessTypeSetting,
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_IdentityAuthSetting,
                PageViewModel = new object(),
                Order = 3
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_WorkTimeSetting,
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_BusinessTypeSetting,
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_IdentityAuthSetting,
                PageViewModel = new object(),
                Order = 3
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_WorkTimeSetting,
                PageViewModel = new object(),
                Order = 1
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_BusinessTypeSetting,
                PageViewModel = new object(),
                Order = 2
            },
            new SettingMenuItem()
            {
                Title = Resources.Menu_IdentityAuthSetting,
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