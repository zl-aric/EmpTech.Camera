using EmpTech.Camera.Service.Enums;

namespace EmpTech.Camera.Service.Printer.Photo;

public class PhotoMockPrinter : IPhotoPrinter
{
    public async Task<bool> OpenAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public async Task<bool> StopAsync(int? timeout = null)
    {
        return await Task.FromResult(true);
    }

    public async Task<bool> PrintAsync(string picPath, PhotoTemplateType type = PhotoTemplateType.SmallTemplate,
        int? timeout = null)
    {
        return await Task.FromResult(true);
    }
}