using EmpTech.Camera.Service.Printer.Photo;
using EmpTech.Core.Enums;
using EmpTech.DisService;
using EmpTech.Printer.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Printer.DisPhotoPrint;

public class PhotoPrinter(
    ILogger<PhotoPrinter> logger,
    IOptionsMonitor<PhotoPrinterOption> printerOptions,
    DisWebSocketWrapper disWebSocketWrapper) : IPrinter
{
    private const string Photo1InchECLPath = "photo1inch.ecl";
    private const string Photo2InchECLPath = "photo2inch.ecl";

    public async Task<bool> OpenAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(PhotoPrinterConstants.DeviceName,
            PhotoPrinterConstants.OpenCmd, timeout, printerOptions.CurrentValue.Station);
        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestAsync(PhotoPrinterConstants.DeviceName,
            PhotoPrinterConstants.StopCmd, timeout, printerOptions.CurrentValue.Station);
        return responseModel.IsSuccess;
    }

    public async Task<bool> PrintAsync(BasePrinterModel model, int? timeout = null)
    {
        var realModel = model as PhotoPrinterModel;
        realModel.CfgName = realModel.PhotoTemplateType switch
        {
            PhotoTemplateType.SmallTemplate => $"{AppContext.BaseDirectory}{Photo1InchECLPath}",
            PhotoTemplateType.LargeTemplate => $"{AppContext.BaseDirectory}{Photo2InchECLPath}",
            _ => throw new ArgumentOutOfRangeException(nameof(realModel.PhotoTemplateType), realModel.PhotoTemplateType, null)
        };

        var responseModel = await disWebSocketWrapper.RequestWithParamAsync(PhotoPrinterConstants.DeviceName,
            PhotoPrinterConstants.LayoutPrintCmd, realModel, timeout, printerOptions.CurrentValue.Station);
        return responseModel.IsSuccess;
    }
}