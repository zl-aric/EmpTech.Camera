using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls.Shapes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.Printer.EntrySlip;
using EmpTech.Camera.Service.Printer.Photo;
using EmpTech.Camera.Service.WorkFlow;
using Path = System.IO.Path;

namespace EmpTech.Camera.App.ViewModels;

public partial class EntrySlipPrinterViewModel : ViewModelBase
{
    private readonly IEntrySlipPrinter? _printer;

    public EntrySlipPrinterViewModel()
    {
    }

    public EntrySlipPrinterViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IEntrySlipPrinter printer,
        IAudioService audioService,
        FlowData flowData)
        : base(navigationService, localizationService, audioService, flowData)
    {
        this._printer = printer;
    }
}