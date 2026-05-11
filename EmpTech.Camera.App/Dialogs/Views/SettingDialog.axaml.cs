using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace EmpTech.Camera.App.Dialogs.Views;

public partial class SettingDialog : Window
{
    public SettingDialog()
    {
        InitializeComponent();
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        // 必须延迟执行：X11 窗口管理器在 OnOpened 时还未完成子窗口布局，
        // 立即设置 Position/Size 会被窗口管理器覆盖
        Dispatcher.UIThread.Post(EnsureFullScreen, DispatcherPriority.Loaded);
    }

    private void EnsureFullScreen()
    {
        // 优先使用 ScreenFromTopLevel 找到 Owner 所在屏幕，比 Primary 更准确（多显示器）
        var owner = Owner as Window;
        var screen = owner != null
            ? Screens?.ScreenFromTopLevel(owner)
              ?? Screens?.Primary
              ?? Screens?.All?.FirstOrDefault()
            : Screens?.Primary ?? Screens?.All?.FirstOrDefault();

        if (screen != null)
        {
            var scaling = screen.Scaling;
            // Screen.Bounds 是设备像素（PixelRect），Window.Width/Height 是逻辑像素
            Width = screen.Bounds.Width / scaling;
            Height = screen.Bounds.Height / scaling;
            // Screen.Bounds 位置是设备像素坐标，Window.Position 也是设备像素坐标（PixelPoint）
            Position = new PixelPoint(screen.Bounds.X, screen.Bounds.Y);
        }
        else if (owner != null)
        {
            // 回退方案：匹配 Owner 窗口尺寸和位置
            Width = owner.Bounds.Width;
            Height = owner.Bounds.Height;
            Position = owner.Position;
        }
    }
}
