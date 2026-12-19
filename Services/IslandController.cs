using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Threading;
using DynamicIsland.Desktop.Models;

namespace DynamicIsland.Desktop.Services;

public sealed class IslandController
{
    public ObservableCollection<ActivityItem> Activities { get; } = new();
    public event EventHandler? Changed;
    private readonly DispatcherTimer _timerTick;
    private readonly DispatcherTimer _stopwatchTick;
    private TimeSpan _remaining;
    private readonly Stopwatch _stopwatch = new();
    public bool IsExpanded { get; private set; }
    public string ClockText => DateTime.Now.ToString("h:mm");
    public string PrimaryText => Activities.FirstOrDefault()?.Title ?? "Dynamic Island";

    public IslandController()
    {
        _timerTick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timerTick.Tick += (_, _) =>
        {
            _remaining -= TimeSpan.FromSeconds(1);
            var item = Find("timer");
            if (item != null)
            {
                item.Subtitle = _remaining <= TimeSpan.Zero ? "Timer complete" : $"{(int)_remaining.TotalMinutes:00}:{_remaining.Seconds:00} remaining";
                if (_remaining <= TimeSpan.Zero) _timerTick.Stop();
            }
            Changed?.Invoke(this, EventArgs.Empty);
        };
        _stopwatchTick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _stopwatchTick.Tick += (_, _) =>
        {
            var item = Find("stopwatch");
            if (item != null) item.Subtitle = _stopwatch.Elapsed.ToString(@"hh\:mm\:ss");
        };
        Activities.CollectionChanged += (_, _) => Changed?.Invoke(this, EventArgs.Empty);
    }

    public void ToggleExpanded() { IsExpanded = !IsExpanded; Changed?.Invoke(this, EventArgs.Empty); }
    public void SetExpanded(bool value) { IsExpanded = value; Changed?.Invoke(this, EventArgs.Empty); }
    public ActivityItem? Find(string key) => Activities.FirstOrDefault(x => x.Key == key);

    public void StartTimer(int minutes = 25)
    {
        if (Find("timer") is null) Activities.Insert(0, new ActivityItem("timer", "Focus Timer", "25:00 remaining", "\uE121"));
        _remaining = TimeSpan.FromMinutes(Math.Clamp(minutes, 1, 180));
        Find("timer")!.Subtitle = $"{(int)_remaining.TotalMinutes:00}:{_remaining.Seconds:00} remaining";
        Find("timer")!.IsPaused = false;
        _timerTick.Start();
        SetExpanded(true);
    }

    public void ToggleTimer()
    {
        var item = Find("timer");
        if (item == null) { StartTimer(); return; }
        if (_timerTick.IsEnabled) { _timerTick.Stop(); item.IsPaused = true; item.Subtitle = "Paused"; }
        else { _timerTick.Start(); item.IsPaused = false; }
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void StartStopwatch()
    {
        if (Find("stopwatch") is null) Activities.Insert(0, new ActivityItem("stopwatch", "Stopwatch", "00:00:00", "\uE916"));
        _stopwatch.Start();
        _stopwatchTick.Start();
        SetExpanded(true);
    }

    public void ToggleStopwatch()
    {
        if (_stopwatch.IsRunning) { _stopwatch.Stop(); _stopwatchTick.Stop(); }
        else { _stopwatch.Start(); _stopwatchTick.Start(); }
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void AddMedia()
    {
        if (Find("media") is null) Activities.Insert(0, new ActivityItem("media", "Media Controls", "Ready · Use playback keys", "\uE189"));
        SetExpanded(true);
    }

    public void AddActivity(string key, string title, string subtitle, string glyph)
    {
        var existing = Find(key);
        if (existing is null) Activities.Insert(0, new ActivityItem(key, title, subtitle, glyph));
        else existing.Subtitle = subtitle;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Remove(string key)
    {
        if (key == "timer") _timerTick.Stop();
        if (key == "stopwatch") { _stopwatch.Stop(); _stopwatch.Reset(); _stopwatchTick.Stop(); }
        var item = Find(key);
        if (item != null) Activities.Remove(item);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void MediaKey(byte keyCode)
    {
        Native.MediaKey(keyCode);
        var item = Find("media");
        if (item == null) { AddMedia(); item = Find("media"); }
        if (keyCode == 0xB3) item!.Subtitle = item.Subtitle.StartsWith("Playing") ? "Paused" : "Playing";
        else if (keyCode == 0xB0) item!.Subtitle = "Next track";
        else if (keyCode == 0xB1) item!.Subtitle = "Previous track";
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
