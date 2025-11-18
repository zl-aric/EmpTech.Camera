using Avalonia.Controls;
using EmpTech.ManualCheck.TestApp.ViewModels;
using System;

namespace EmpTech.ManualCheck.TestApp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        
        if (DataContext is MainWindowViewModel viewModel)
        {
            // 设置窗口引用，用于文件选择对话框
            viewModel.SetWindow(this);
        }
    }
}