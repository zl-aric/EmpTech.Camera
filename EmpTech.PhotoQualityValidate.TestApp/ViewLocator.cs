using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using EmpTech.PhotoQualityValidate.TestApp.ViewModels;

namespace EmpTech.PhotoQualityValidate.TestApp;

public class ViewLocator : IDataTemplate
{
    public Avalonia.Controls.Control? Build(object? param)
    {
        if (param is null) return null;

        var name = param.GetType().FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);
        var type = Type.GetType(name);

        if (type != null)
            return (Avalonia.Controls.Control)Activator.CreateInstance(type)!;

        return new TextBlock { Text = "Not Found: " + name };
    }

    public bool Match(object? data) => data is ViewModelBase;
}
