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
        
        // 添加调试信息
        this.Opened += MianWindowView_Opened;
    }
    
    private void MianWindowView_Opened(object sender, EventArgs e)
    {
        var overlay = this.FindControl<Grid>("Overlay");
        var overlayContent = this.FindControl<ContentControl>("OverlayContent");
        
        Console.WriteLine($"MainWindow opened - Overlay found: {overlay != null}");
        Console.WriteLine($"MainWindow opened - OverlayContent found: {overlayContent != null}");
        
        if (overlay != null)
        {
            Console.WriteLine($"Overlay initial visibility: {overlay.IsVisible}");
            overlay.PropertyChanged += (s, args) => {
                if (args.Property == Grid.IsVisibleProperty)
                {
                    Console.WriteLine($"Overlay visibility changed to: {overlay.IsVisible}");
                }
            };
        }
    }
}