using Avalonia.Controls;
using System;

namespace EmpTech.Camera.App.Dialogs.Views;

public partial class ExceptionDialog : UserControl
{
    public ExceptionDialog()
    {
        Console.WriteLine("ExceptionDialog constructor called");
        InitializeComponent();
        Console.WriteLine("ExceptionDialog initialized");
    }
    
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        Console.WriteLine($"ExceptionDialog DataContext changed: {DataContext?.GetType().FullName ?? "null"}");
    }
}