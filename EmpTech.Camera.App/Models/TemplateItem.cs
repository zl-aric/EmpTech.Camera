using EmpTech.Camera.Service.Enums;

namespace EmpTech.Camera.App.Models;

public class TemplateItem
{
    public string PhotoPath { get; set; }
    
    public PhotoTemplateType Template { get; set; }
}