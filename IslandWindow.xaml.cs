using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace DynamicIsland.Desktop;

public partial class IslandWindow : Window
{
    private readonly AppRuntime _runtime;
    private bool _manualPosition;
    private bool _wasExpanded;
    private int _lastActivityCount = -1;
    private readonly DispatcherTimer _autoCollapse = new() { Interval = TimeSpan.FromSeconds(6) };
    public IslandWindow()
    {
        InitializeComponent();
        _runtime = ((App)Application.Current).Runtime;
        ActivitiesList.ItemsSource = _runtime.Island.Activities;
        _runtime.Island.Changed += (_, _) => Dispatcher.BeginInvoke(RefreshContent);
        _runtime.Island.Activities.CollectionChanged += Activities_CollectionChanged;
        _autoCollapse.Tick += (_, _) => { _autoCollapse.Stop(); if (_runtime.Island.IsExpanded) _runtime.Island.SetExpanded(false); };
    }
    private void Window_Loaded(object sender, RoutedEventArgs e) { PositionTopCenter(); ApplySettings(); RefreshContent(); }
    private void Activities_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => Dispatcher.BeginInvoke(RefreshContent);
    private void PositionTopCenter()
    {
        if (_manualPosition) return;
        Left = Math.Max(0, (SystemParameters.PrimaryScreenWidth - Width) / 2);
        Top = _runtime.Settings.IslandTop;
    }
    public void ApplySettings()
    {
        Shell.Opacity = Math.Clamp(_runtime.Settings.IslandOpacity, 0.65, 1.0);
        PositionTopCenter();
        if (_runtime.Settings.AutoCollapse) _autoCollapse.Interval = TimeSpan.FromSeconds(Math.Clamp(_runtime.Settings.AutoCollapseSeconds, 2, 30));
    }
    private void RefreshContent()
    {
        var count = _runtime.Island.Activities.Count;
        CompactTitle.Text = count == 0 ? "Dynamic Island" : _runtime.Island.Activities[0].Title;
        CompactSubtitle.Text = count == 0 ? DateTime.Now.ToString("h:mm · ddd, dd MMM") : _runtime.Island.Activities[0].Subtitle;
        ActivityCount.Text = count.ToString();
        HeaderSubtitle.Text = count == 0 ? "Ready for activity" : $"{count} live {(count == 1 ? "activity" : "activities")}";
        var expanded = _runtime.Island.IsExpanded;
        if (expanded && !_wasExpanded)
        {
            _wasExpanded = true;
            Expand();
        }
        else if (expanded && count != _lastActivityCount)
        {
            ResizeExpanded();
        }
        else if (!expanded && _wasExpanded)
        {
            _wasExpanded = false;
            Collapse();
        }
        _lastActivityCount = count;
    }
    private void Shell_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2) { OpenSettings(); return; }
        _runtime.Island.ToggleExpanded();
    }
    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed && e.ClickCount == 1)
        {
            try { DragMove(); _manualPosition = true; } catch { }
        }
    }
    private void Expand()
    {
        _autoCollapse.Stop();
        if (_runtime.Settings.AutoCollapse) _autoCollapse.Start();
        ResizeExpanded();
    }
    private void ResizeExpanded()
    {
        var count = Math.Max(1, _runtime.Island.Activities.Count);
        var targetWidth = Math.Min(SystemParameters.PrimaryScreenWidth - 28, Math.Max(360, 390 + Math.Min(count - 1, 4) * 46));
        var targetHeight = Math.Min(470, 94 + Math.Min(count, 5) * 58);
        AnimateSize(targetWidth, targetHeight, true);
    }
    private void Collapse()
    {
        AnimateSize(300, 48, false);
        _autoCollapse.Stop();
    }
    private void AnimateSize(double width, double height, bool expanded)
    {
        PositionTopCenterFor(width);
        var mode = _runtime.Settings.AnimationMode;
        IEasingFunction easing = mode switch
        {
            "Snappy" => new CubicEase { EasingMode = EasingMode.EaseOut },
            "Gentle" => new SineEase { EasingMode = EasingMode.EaseInOut },
            "Bounce" => new BounceEase { Bounces = 1, Bounciness = 1.5, EasingMode = EasingMode.EaseOut },
            "Elastic" => new ElasticEase { Oscillations = 1, Springiness = 5, EasingMode = EasingMode.EaseOut },
            "Glide" => new QuadraticEase { EasingMode = EasingMode.EaseInOut },
            _ => new BackEase { Amplitude = 0.12, EasingMode = EasingMode.EaseOut }
        };
        var duration = mode == "Snappy" ? 0.16 : mode == "Gentle" ? 0.34 : 0.27;
        BeginAnimation(WidthProperty, new DoubleAnimation(Width, width, TimeSpan.FromSeconds(duration)) { EasingFunction = easing });
        BeginAnimation(HeightProperty, new DoubleAnimation(Height, height, TimeSpan.FromSeconds(duration)) { EasingFunction = easing });
        CompactView.Visibility = expanded ? Visibility.Collapsed : Visibility.Visible;
        ExpandedView.Visibility = expanded ? Visibility.Visible : Visibility.Collapsed;
        ExpandedView.BeginAnimation(OpacityProperty, new DoubleAnimation(expanded ? 0 : 1, expanded ? 1 : 0, TimeSpan.FromSeconds(0.15)));
    }
    private void PositionTopCenterFor(double width)
    {
        if (!_manualPosition) Left = Math.Max(0, (SystemParameters.PrimaryScreenWidth - width) / 2);
    }
    private void Collapse_Click(object sender, RoutedEventArgs e) => _runtime.Island.SetExpanded(false);
    private void ActivityAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string key }) return;
        switch (key)
        {
            case "timer": _runtime.Island.ToggleTimer(); break;
            case "stopwatch": _runtime.Island.ToggleStopwatch(); break;
            case "media": _runtime.Island.MediaKey(0xB3); break;
        }
    }
    private void RemoveActivity_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string key }) _runtime.Island.Remove(key);
    }
    private void OpenSettings()
    {
        foreach (Window window in Application.Current.Windows)
            if (window is MainWindow main) { main.Show(); main.Activate(); return; }
        new MainWindow().Show();
    }
}
