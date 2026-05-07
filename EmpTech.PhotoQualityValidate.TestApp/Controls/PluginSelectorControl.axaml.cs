using Avalonia.Controls;
using EmpTech.PhotoQualityValidate.TestApp.ViewModels;

namespace EmpTech.PhotoQualityValidate.TestApp.Controls;

public partial class PluginSelectorControl : UserControl
{
    public PluginSelectorControl()
    {
        InitializeComponent();
        DataContext = new PluginSelectorViewModel();
    }

    /// <summary>提供对内部 ViewModel 的访问，方便宿主订阅事件</summary>
    public PluginSelectorViewModel ViewModel => (PluginSelectorViewModel)DataContext!;
}
