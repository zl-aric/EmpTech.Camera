using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Trace;
using EmpTech.Camera.Service.IDCard;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthByScanViewModel : ViewModelBase
{
    private readonly IdCardReader? _idCardReader;
    private readonly ILogger<AuthByScanViewModel>? _logger;
    
    public AuthByScanViewModel() : base()
    {
    }

    public AuthByScanViewModel(IdCardReader idCardReader, INavigationService navigationService,
        ILogger<AuthByScanViewModel> logger) : base(navigationService)
    {
        this._idCardReader = idCardReader;
        this._logger = logger;
        this.CanNextStep = false;
    }

    [RelayCommand]
    public async Task StartReading()
    {
        if (this._idCardReader != null)
        {
            _ = await this._idCardReader.OpenAsync();
            var idCardInfo = await this._idCardReader.ReadAsync();
            CanNextStep = true;
        }
    }

    [RelayCommand]
    public async Task StopReading()
    {
        if (this._idCardReader != null)
        {
            await _idCardReader.StopAsync();
            await _idCardReader.CloseAsync();
        }
    }
}