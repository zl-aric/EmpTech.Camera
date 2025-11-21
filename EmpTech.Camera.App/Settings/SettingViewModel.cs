using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using EmpTech.Camera.App.Settings.General;
using Microsoft.Extensions.Options;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Settings
{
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

        public SettingViewModel(IServiceProvider provider) : base(provider)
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
        public async Task Close()
        {
           await GoHomeAsync();
        }

        private Control? CreatePageControl(SettingMenuItem item)
        {
            if (item?.PageViewModel == null)
                return null;

            object? viewModel = null;
            
            // 检查PageViewModel是否需要IServiceProvider参数
            var constructors = item.PageViewModel.GetConstructors();
            var hasParameterlessConstructor = constructors.Any(c => c.GetParameters().Length == 0);
            var hasServiceProviderConstructor = constructors.Any(c => 
                c.GetParameters().Length == 1 && 
                c.GetParameters()[0].ParameterType == typeof(IServiceProvider));

            // 如果有无参构造函数，优先使用无参构造函数
            if (hasParameterlessConstructor)
            {
                viewModel = Activator.CreateInstance(item.PageViewModel);
            }
            // 如果只有需要IServiceProvider的构造函数，则使用依赖注入创建
            else if (hasServiceProviderConstructor && ServiceProvider != null)
            {
                viewModel = ActivatorUtilities.CreateInstance(ServiceProvider, item.PageViewModel);
            }
            // 如果都不存在，则尝试使用Activator.CreateInstance（可能会抛出异常）
            else
            {
                try
                {
                    viewModel = Activator.CreateInstance(item.PageViewModel);
                }
                catch
                {
                    // 如果创建失败，返回null
                    return null;
                }
            }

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
            // 获取当前程序集，或者你设置页所在的特定程序集
            var assembly = typeof(SettingViewModel).Assembly;

            // 找到所有以 SettingModel 结尾的类型
            var settingViewModels = assembly.GetTypes()
                .Where(t => t is { IsClass: true, IsAbstract: false } && t.Name.EndsWith("SettingModel"))
                .ToList();

            var items = new List<SettingMenuItem>();

            var order = 1;
            foreach (var vmType in settingViewModels)
            {
                // 根据命名约定生成 Title，例如 "WorkTimeSettingModel" -> "Menu.WorkTimeSetting"
                var key = "Menu." + vmType.Name.Replace("SettingModel", "Setting");
                var title = GetLocalizedString(key);

                items.Add(new SettingMenuItem()
                {
                    Title = title,
                    PageViewModel = vmType,
                    Order = order++
                });
            }

            MenuItems = new ObservableCollection<SettingMenuItem>(
                items.OrderBy(x => x.Order)
            );

            // 默认选中第一项
            SelectedMenuItem = MenuItems.FirstOrDefault();
            CurrentSettingPage = CreatePageControl(SelectedMenuItem!);
        }
    }
}