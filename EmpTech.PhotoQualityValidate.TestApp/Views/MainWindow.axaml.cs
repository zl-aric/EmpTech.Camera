using System;
using Avalonia.Controls;
using EmpTech.PhotoQualityValidate.TestApp.ViewModels;

namespace EmpTech.PhotoQualityValidate.TestApp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        WireControls();
    }

    private void WireControls()
    {
        // 订阅插件选择事件：当用户切换插件时，同步更新配置控件和调用控件
        SelectorCtrl.ViewModel.PluginChanged += pluginKey =>
        {
            OptionCtrl.ViewModel.LoadPlugin(pluginKey);
            InvokeCtrl.ViewModel.LoadPlugin(pluginKey);
        };

        // 将 DI 容器注入到调用控件
        if (App.Services is not null)
            InvokeCtrl.ViewModel.SetServiceProvider(App.Services);

        // 用初始选中的插件触发一次同步
        var initialKey = SelectorCtrl.ViewModel.SelectedPlugin?.Key;
        if (initialKey is not null)
        {
            OptionCtrl.ViewModel.LoadPlugin(initialKey);
            InvokeCtrl.ViewModel.LoadPlugin(initialKey);
        }
    }
}
