using Avalonia.Controls;
using EmpTech.PhotoStore.TestApp.ViewModels;

namespace EmpTech.PhotoStore.TestApp.Controls;

public partial class PluginOptionControl : UserControl
{
    public PluginOptionControl()
    {
        InitializeComponent();
        DataContext = new PluginOptionViewModel();
    }

    /// <summary>提供对内部 ViewModel 的访问</summary>
    public PluginOptionViewModel ViewModel => (PluginOptionViewModel)DataContext!;
}
