using Avalonia.Controls;
using EmpTech.PhotoStore.TestApp.ViewModels;

namespace EmpTech.PhotoStore.TestApp.Controls;

public partial class PluginInvokeControl : UserControl
{
    public PluginInvokeControl()
    {
        InitializeComponent();
        DataContext = new PluginInvokeViewModel();
    }

    /// <summary>提供对内部 ViewModel 的访问</summary>
    public PluginInvokeViewModel ViewModel => (PluginInvokeViewModel)DataContext!;
}
