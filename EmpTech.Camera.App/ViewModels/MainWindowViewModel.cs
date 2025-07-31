using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using EmpTech.Camera.App.Trace;
using EmpTech.Camera.Service.Logic;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Input;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ILogger<MainWindowViewModel> _logger;
    private readonly AccountService _accountService;

    public MainWindowViewModel()
    {
        
    }

    public MainWindowViewModel(ILogger<MainWindowViewModel> logger, AccountService accountService)
    {
        _logger = logger;
        var parentContext = Activity.Current?.Context ?? default;
        _logger.LogInformation("MainWindowViewModel created");
        _accountService = accountService;

        TracedMessenger.Default.Register<MyMessage>(this, (obj, message) =>
        {
            _logger.LogInformation($"Received: {message.Content}");
            CloseCameraCommand.Execute(null); // Example of executing a command in response to a message
        });
    }

    [RelayCommand]
    public void Mytest()
    {
        _logger.LogInformation("Mytest");
    }

    public IAsyncRelayCommand<int> AsyncRelayCommand2 => new AsyncRelayCommand<int>(async (param) =>
    {
        _logger.LogInformation("AsyncRelayCommand with parameter {Param} executed", param);
        await Task.Delay(1000); // Simulate some async work
    }).WithAsyncTracing(); // Add tracing to the command

    public IAsyncRelayCommand AsyncRelayCommand => new AsyncRelayCommand(async () =>
    {
        _logger.LogInformation("AsyncRelayCommand executed");
        await Task.Delay(1000); // Simulate some async work
    }).WithAsyncTracing(); // Add tracing to the command

    public ICommand OpenCameraCommand => new RelayCommand(() =>
    {
        _logger.LogInformation("OpenCameraCommand executed");
        TracedMessenger.Default.Send(new MyMessage("Camera opened successfully!"));
    }).WithTracing(); // Add tracing to the command


    public ICommand CloseCameraCommand => new RelayCommand(() =>
    {
        _logger.LogInformation("CloseCameraCommand executed");

        _accountService.Login("admin", "Xd@emp1024").ContinueWith(task =>
        {
            if (task.Result)
            {
                _logger.LogInformation("Login successful for user: testUser");
            }
            else
            {
                _logger.LogWarning("Login failed for user: testUser");
            }
        });
    }).WithTracing(); // Add tracing to the command

    public string Greeting { get; } = "Welcome to Avalonia!";

    public class MyMessage
    {
        public string Content { get; }

        public MyMessage(string content)
        {
            Content = content;
        }
    }
}