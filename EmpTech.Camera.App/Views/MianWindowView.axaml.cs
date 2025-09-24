using Avalonia.Controls;
using EmpTech.Camera.App.Dialogs;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace EmpTech.Camera.App.Views;

public partial class MianWindowView : Window
{
    public MianWindowView()
    {
        InitializeComponent();
        // 将当前 Window 注入 DialogService
        var dialogService = App.Services!.GetRequiredService<IDialogService>();
        dialogService.SetOwner(this);
    }
}