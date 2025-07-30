using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Windows.Input;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public readonly ILogger<MainWindowViewModel> _logger;

    public ICommand OpenCameraCommand => new RelayCommand(() =>
    {
        _logger.LogInformation("OpenCameraCommand executed");

        //发送消息或执行其他操作
        
    }).WithTracing(); // Add tracing to the command

    public MainWindowViewModel(ILogger<MainWindowViewModel> logger)
    {
        _logger = logger;
        var parentContext = Activity.Current?.Context ?? default;
        _logger.LogInformation("MainWindowViewModel created");
    }

    public string Greeting { get; } = "Welcome to Avalonia!";
}