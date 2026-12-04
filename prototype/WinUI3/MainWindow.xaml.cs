using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Hermes.Prototype.Models;
using Hermes.Prototype.Services;

namespace Hermes.Prototype;

public sealed partial class MainWindow : Window
{
    public ObservableCollection<MonitorInfo> Monitors { get; } = new();

    private SurfaceWindow? _dockWindow;
    private SurfaceWindow? _notchWindow;

    public MainWindow()
    {
        InitializeComponent();
        RefreshMonitors();
    }

    private void RefreshMonitors()
    {
        Monitors.Clear();
        foreach (var monitor in MonitorService.Enumerate())
        {
            Monitors.Add(monitor);
        }

        if (Monitors.Count == 0)
        {
            StatusText.Text = "Windows no devolvió monitores disponibles.";
            return;
        }

        MonitorPicker.SelectedIndex = 0;
        StatusText.Text = $"Detectados {Monitors.Count} monitor(es). Las coordenadas se muestran en píxeles físicos.";
    }

    private MonitorInfo? SelectedMonitor => MonitorPicker.SelectedItem as MonitorInfo;

    private void ShowDock_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedMonitor is not { } monitor)
        {
            StatusText.Text = "Selecciona un monitor primero.";
            return;
        }

        _dockWindow?.Close();
        _dockWindow = new SurfaceWindow(SurfaceKind.Dock, monitor);
        _dockWindow.Closed += (_, _) => _dockWindow = null;
        _dockWindow.Activate();
        StatusText.Text = $"Dock simulado abierto en {monitor.DeviceName}.";
    }

    private void ShowNotch_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedMonitor is not { } monitor)
        {
            StatusText.Text = "Selecciona un monitor primero.";
            return;
        }

        _notchWindow?.Close();
        _notchWindow = new SurfaceWindow(SurfaceKind.Notch, monitor);
        _notchWindow.Closed += (_, _) => _notchWindow = null;
        _notchWindow.Activate();
        StatusText.Text = $"Notch simulado abierto en {monitor.DeviceName}.";
    }

    private void CloseSurfaces_Click(object sender, RoutedEventArgs e)
    {
        _dockWindow?.Close();
        _notchWindow?.Close();
        _dockWindow = null;
        _notchWindow = null;
        StatusText.Text = "Se cerraron las superficies de prueba.";
    }
}
