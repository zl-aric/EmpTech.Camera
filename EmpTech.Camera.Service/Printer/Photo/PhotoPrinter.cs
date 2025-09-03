using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.Service.Printer.Photo;

public class PhotoPrinter(
    ILogger<PhotoPrinter> logger,
    IOptionsMonitor<PhotoPrinterSetting> printerOptions,
    DisWebSocketWrapper disWebSocketWrapper) : IPhotoPrinter
{
    private const string Photo1InchECLPath = "Printer/Photo/photo1inch.ecl";
    private const string Photo2InchECLPath = "Printer/Photo/photo2inch.ecl";

    public async Task<bool> OpenAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(PrinterConstants.DeviceName,
            PrinterConstants.OpenCmd, timeout, printerOptions.CurrentValue.Station);
        return responseModel.IsSuccess;
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        var responseModel = await disWebSocketWrapper.RequestWithOutParamAsync(PrinterConstants.DeviceName,
            PrinterConstants.StopCmd, timeout, printerOptions.CurrentValue.Station);
        return responseModel.IsSuccess;
    }

    public async Task<bool> PrintAsync(string picPath, PhotoTemplateType type = PhotoTemplateType.SmallTemplate,
        int? timeout = null)
    {
        var printerDto = new PhotoPrinterDto
        {
            PicPath = picPath,
            CfgName = type switch
            {
                PhotoTemplateType.SmallTemplate => $"{AppContext.BaseDirectory}{Photo1InchECLPath}",
                PhotoTemplateType.LargeTemplate => $"{AppContext.BaseDirectory}{Photo2InchECLPath}",
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            }
        };
        var responseModel = await disWebSocketWrapper.RequestWithParamAsync(PrinterConstants.DeviceName,
            PrinterConstants.LayoutPrintCmd, printerDto, timeout, printerOptions.CurrentValue.Station);
        return responseModel.IsSuccess;
    }
}