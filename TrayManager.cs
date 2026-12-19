using System.Drawing;
using System.Windows;
using Forms = System.Windows.Forms;

namespace DynamicIsland.Desktop;

public sealed class TrayManager : IDisposable
{
    private readonly Forms.NotifyIcon _icon;
    public TrayManager()
    {
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Open settings", null, (_, _) => Application.Current.Dispatcher.Invoke(() => ShowMain()));
        menu.Items.Add("Toggle Island", null, (_, _) => Application.Current.Dispatcher.Invoke(() => ((App)Application.Current).Runtime.Island.ToggleExpanded()));
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => Application.Current.Dispatcher.Invoke(() => Application.Current.Shutdown()));
        _icon = new Forms.NotifyIcon { Icon = SystemIcons.Application, Text = "TOJI Dynamic Island", ContextMenuStrip = menu, Visible = true };
        _icon.DoubleClick += (_, _) => Application.Current.Dispatcher.Invoke(ShowMain);
    }
    private static void ShowMain()
    {
        foreach (Window window in Application.Current.Windows)
            if (window is MainWindow main) { main.Show(); main.WindowState = WindowState.Normal; main.Activate(); return; }
    }
    public void Dispose() { _icon.Visible = false; _icon.Dispose(); }
}
