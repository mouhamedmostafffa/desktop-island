namespace DynamicIsland.Desktop.Models;

public sealed class AppSettings
{
    public double IslandOpacity { get; set; } = 0.94;
    public string AccentColor { get; set; } = "#BDA0F5";
    public string AnimationMode { get; set; } = "Fluid";
    public bool AutoCollapse { get; set; } = false;
    public int AutoCollapseSeconds { get; set; } = 6;
    public bool StartWithWindows { get; set; } = false;
    public bool CustomVolumeHud { get; set; } = false;
    public double VolumeStep { get; set; } = 0.025;
    public bool ShowSeconds { get; set; } = true;
    public string QuickNote { get; set; } = "";
    public double IslandTop { get; set; } = 12;
}
