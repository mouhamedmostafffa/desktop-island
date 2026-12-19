using Microsoft.Win32;
using System.Windows.Threading;

namespace DynamicIsland.Desktop.Services;

// Best-effort reader of Windows capability usage timestamps. Windows may hide or delay these values.
public sealed class PrivacyWatcher : IDisposable
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(2) };
    private readonly IslandController _island;
    public PrivacyWatcher(IslandController island) { _island = island; _timer.Tick += (_, _) => Refresh(); _timer.Start(); Refresh(); }
    private void Refresh()
    {
        Update("microphone", "Microphone", "\uE720", @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\microphone");
        Update("camera", "Camera", "\uE722", @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\webcam");
    }
    private void Update(string id, string title, string glyph, string path)
    {
        var active = false;
        try { using var root = Registry.CurrentUser.OpenSubKey(path); if (root != null) active = Check(root); } catch { }
        if (active) _island.AddActivity(id, title, "In use", glyph);
        else if (_island.Find(id) != null) _island.Remove(id);
    }
    private static bool Check(RegistryKey key)
    {
        try
        {
            var start = Convert.ToInt64(key.GetValue("LastUsedTimeStart", 0L));
            var stop = Convert.ToInt64(key.GetValue("LastUsedTimeStop", 0L));
            if (start > 0 && start > stop) return true;
            foreach (var name in key.GetSubKeyNames()) using (var child = key.OpenSubKey(name)) if (child != null && Check(child)) return true;
        }
        catch { }
        return false;
    }
    public void Dispose() => _timer.Stop();
}
