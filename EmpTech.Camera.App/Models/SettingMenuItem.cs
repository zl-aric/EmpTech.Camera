using System;

namespace EmpTech.Camera.App.Models;

public class SettingMenuItem
{
    public string Title { get; set; }
    public Type PageViewModel { get; set; }
    public int Order { get; set; }
}