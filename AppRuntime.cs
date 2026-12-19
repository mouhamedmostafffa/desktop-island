using System.Windows;
using DynamicIsland.Desktop.Models;
using DynamicIsland.Desktop.Services;

namespace DynamicIsland.Desktop;

public sealed class AppRuntime : IDisposable
{
    public SettingsStore Store { get; } = new();
    public AppSettings Settings { get; }
    public IslandController Island { get; } = new();
    public IslandWindow IslandWindow { get; private set; } = null!;
    public VolumeHudWindow VolumeHud { get; private set; } = null!;
    public VolumeController Volume { get; private set; } = null!;
    public NetworkMonitor Network { get; } = new();
    public PrivacyWatcher Privacy { get; private set; } = null!;
    public TrayManager Tray { get; private set; } = null!;
    public event EventHandler<string>? NetworkTextChanged;

    public AppRuntime() { Settings = Store.Load(); }
    public void Start()
    {
        IslandWindow = new IslandWindow();
        VolumeHud = new VolumeHudWindow();
        Volume = new VolumeController(level => Application.Current.Dispatcher.BeginInvoke(() => VolumeHud.ShowLevel(level))) { Step = (float)Settings.VolumeStep };
        if (Settings.CustomVolumeHud) { try { Volume.SetEnabled(true); } catch { Settings.CustomVolumeHud = false; Store.Save(Settings); } }
        Privacy = new PrivacyWatcher(Island);
        Tray = new TrayManager();
        IslandWindow.Show();
        Network.Updated += (_, value) => NetworkTextChanged?.Invoke(this, value);
    }
    public void ApplySettings()
    {
        Store.Save(Settings);
        if (Volume != null) Volume.Step = (float)Settings.VolumeStep;
        IslandWindow.ApplySettings();
        try { Volume?.SetEnabled(Settings.CustomVolumeHud); }
        catch (Exception ex) { Settings.CustomVolumeHud = false; Store.Save(Settings); MessageBox.Show("Custom volume controls could not start: " + ex.Message, "Dynamic Island", MessageBoxButton.OK, MessageBoxImage.Warning); }
        try { StartupManager.SetEnabled(Settings.StartWithWindows); } catch { }
    }
    public void Dispose()
    {
        try { Volume?.Dispose(); } catch { }
        try { Privacy?.Dispose(); } catch { }
        try { Network?.Dispose(); } catch { }
        try { Tray?.Dispose(); } catch { }
        try { IslandWindow?.Close(); VolumeHud?.Close(); } catch { }
    }
}
