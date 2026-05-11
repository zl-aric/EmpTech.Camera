using System;

namespace EmpTech.Camera.App.Settings;

[AttributeUsage(AttributeTargets.Class)]
public class MenuAttribute : Attribute
{
    public int Order { get; }
    public string? Name { get; set; }
    public string? GroupName { get; set; }

    public MenuAttribute(int order)
    {
        Order = order;
    }
}
