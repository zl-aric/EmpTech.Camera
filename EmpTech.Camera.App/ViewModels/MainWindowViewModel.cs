using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using EmpTech.Camera.App.Trace;
using EmpTech.Camera.Service.Logic;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Windows.Input;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ILogger<MainWindowViewModel> _logger;
    private readonly AccountService _accountService;

    public ICommand OpenCameraCommand => new RelayCommand(() =>
    {
        _logger.LogInformation("OpenCameraCommand executed");
        TracedMessenger.Default.Send(new MyMessage("Camera opened successfully!"));
    }).WithTracing(); // Add tracing to the command

    AsyncRelayCommand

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