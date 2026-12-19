using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DynamicIsland.Desktop.Models;

public sealed class ActivityItem : INotifyPropertyChanged
{
    private string _subtitle;
    private bool _isPaused;
    public string Key { get; }
    public string Title { get; }
    public string Glyph { get; }
    public string Subtitle { get => _subtitle; set { _subtitle = value; OnPropertyChanged(); } }
    public bool IsPaused { get => _isPaused; set { _isPaused = value; OnPropertyChanged(); } }
    public event PropertyChangedEventHandler? PropertyChanged;
    public ActivityItem(string key, string title, string subtitle, string glyph)
    { Key = key; Title = title; _subtitle = subtitle; Glyph = glyph; }
    private void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
