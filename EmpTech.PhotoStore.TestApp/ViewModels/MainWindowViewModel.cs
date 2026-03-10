using EmpTech.PhotoStore.Control.Controls;
using EmpTech.PhotoStore.TestApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.PhotoStore.TestApp.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public string Title { get; } = "照片存储插件测试工具";
}
