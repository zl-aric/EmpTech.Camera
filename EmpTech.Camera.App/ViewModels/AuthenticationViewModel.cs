using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Trace;
using EmpTech.Camera.Service.IDCard;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthenticationViewModel : ViewModelBase
{
    private readonly IdCardReader? _idCardReader;
    public IAsyncRelayCommand? StartReadingCommand { get; set; }
    public IAsyncRelayCommand? StopReadingCommand { get; set; }

    public AuthenticationViewModel()
    {
    }

    public AuthenticationViewModel(IdCardReader idCardReader)
    {
        this._idCardReader = idCardReader;
        this.StartReadingCommand = new AsyncRelayCommand(StartReading).WithAsyncTracing();
        this.StopReadingCommand = new AsyncRelayCommand(StopReading).WithAsyncTracing();
    }


    private async Task StartReading()
    {
        try
        {
            if (this._idCardReader != null)
            {
                _ = await this._idCardReader.OpenAsync();
                var idCardInfo = await this._idCardReader.ReadAsync();
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private async Task StopReading()
    {
        if (this._idCardReader != null)
        {
            await _idCardReader.StopAsync();
            await _idCardReader.CloseAsync();
        }
    }
}