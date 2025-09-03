using EmpTech.Camera.Service.Enums;

namespace EmpTech.Camera.Service.Printer.Photo;

public interface IPhotoPrinter : IPrinter
{
    Task<bool> PrintAsync(string picPath,
        PhotoTemplateType type = PhotoTemplateType.SmallTemplate,
        int? timeout = null);
}