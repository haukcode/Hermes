using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Graphics;
using WinRT.Interop;
using Hermes.Prototype.Models;

namespace Hermes.Prototype;

public sealed partial class SurfaceWindow : Window
{
    private const int DockWidth = 720;
    private const int DockHeight = 88;
    private const int NotchWidth = 360;
    private const int NotchHeight = 64;

    public SurfaceWindow(SurfaceKind kind, MonitorInfo monitor)
    {
        InitializeComponent();

        var width = kind == SurfaceKind.Dock ? DockWidth : NotchWidth;
        var height = kind == SurfaceKind.Dock ? DockHeight : NotchHeight;

        TitleText.Text = kind == SurfaceKind.Dock ? "Dock de prueba" : "Notch de prueba";
        SubtitleText.Text = $"{monitor.DeviceName} · {monitor.Width} × {monitor.Height}";
        LeadingText.Text = kind == SurfaceKind.Dock ? "◉  Inicio" : "●";
        TrailingText.Text = kind == SurfaceKind.Dock ? "●  ●  ●" : "12:45";

        var hwnd = WindowNative.GetWindowHandle(this);
        var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
        var appWindow = AppWindow.GetFromWindowId(windowId);

        var presenter = OverlappedPresenter.Create();
        presenter.SetBorderAndTitleBar(false, false);
        presenter.IsResizable = false;
        presenter.IsMaximizable = false;
        presenter.IsMinimizable = false;
        appWindow.SetPresenter(presenter);
        appWindow.Title = kind == SurfaceKind.Dock ? "Hermes Dock Prototype" : "Hermes Notch Prototype";

        var x = monitor.Left + Math.Max(0, (monitor.Width - width) / 2);
        var y = kind == SurfaceKind.Dock
            ? monitor.Bottom - height - 24
            : monitor.Top + 12;

        appWindow.MoveAndResize(new RectInt32(x, y, width, height));
    }
}
