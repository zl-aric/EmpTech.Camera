using System;
using System.Threading.Tasks;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.Service.Printer;
using EmpTech.Camera.Service.Printer.Photo;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.App.ViewModels;

public class PhotoPrinterViewModel : ViewModelBase
{
    private readonly IOptionsMonitor<PhotoPrintOption>? _option;
    private readonly IPhotoPrinter? _printer;

    public PhotoPrinterViewModel()
    {
    }

    public PhotoPrinterViewModel(INavigationService navigationService,
        IDialogService dialogService,
        ILocalizationService localizationService,
        IServiceProvider serviceProvider,
        IOptionsMonitor<PhotoPrintOption> option,
        IAudioService audioService,
        FlowData flowData,
        ILogger<PhotoTemplateSelectViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        _option = option;

        var key = PrinterConstants.GetPhotoServiceKey(option.CurrentValue.Runtime);
        this._printer = serviceProvider.GetRequiredKeyedService<IPhotoPrinter>(key);
    }

    protected override async Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("照片领取提示");
        if (this._printer != null)
        {
            this.Logger?.LogInformation("开始照片打印");
            await this._printer.PrintAsync(this.FlowData!.SelectedPhoto.PhotoPath, this.FlowData.TemplateType!.Value);
            await Task.Delay(10000);
            this.Logger?.LogInformation("照片打印完成");
        }
        GotToNext();
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
    }

    private void GotToNext()
    {
        if (this._option!.CurrentValue.Enabled)
        {
            this.Logger?.LogInformation("凭条打印开启");
            this.NavigationService?.NavigateTo<EntrySlipPrinterViewModel>();
        }
        else
        {
            this.Logger?.LogInformation("凭条打印未开启");
            this.NavigationService?.NavigateTo<FinishedViewModel>();
        }
    }
}