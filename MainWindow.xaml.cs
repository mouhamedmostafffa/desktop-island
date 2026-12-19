using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using DynamicIsland.Desktop.Models;
using DynamicIsland.Desktop.Services;

namespace DynamicIsland.Desktop;

public partial class MainWindow : Window
{
    private AppRuntime Runtime => ((App)Application.Current).Runtime;
    public MainWindow()
    {
        InitializeComponent();
        ActivityItems.ItemsSource = Runtime.Island.Activities;
        Runtime.Island.Changed += (_, _) => Dispatcher.BeginInvoke(UpdateStatus);
        Runtime.NetworkTextChanged += (_, value) => Dispatcher.BeginInvoke(() => FooterStatus.Text = "Network · " + value);
    }
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        var s = Runtime.Settings;
        OpacitySlider.Value = s.IslandOpacity;
        AnimationCombo.SelectedIndex = Math.Max(0, new[] { "Fluid", "Snappy", "Gentle", "Bounce", "Elastic", "Glide" }.ToList().IndexOf(s.AnimationMode));
        AccentCombo.SelectedIndex = s.AccentColor switch { "#8CCBFF" => 1, "#D0D0D8" => 2, _ => 0 };
        AutoCollapseCheck.IsChecked = s.AutoCollapse;
        StartupCheck.IsChecked = s.StartWithWindows;
        VolumeHudCheck.IsChecked = s.CustomVolumeHud;
        VolumeStepSlider.Value = s.VolumeStep;
        CollapseDelaySlider.Value = s.AutoCollapseSeconds;
        NoteBox.Text = s.QuickNote;
        UpdateStatus();
    }
    private void UpdateStatus()
    {
        PreviewStatus.Text = Runtime.Island.Activities.Count == 0 ? "Ready for activity" : $"{Runtime.Island.Activities.Count} active activities · {Runtime.Island.Activities[0].Title}";
    }
    private void ShowPage(FrameworkElement page)
    {
        OverviewPage.Visibility = Visibility.Collapsed; AppearancePage.Visibility = Visibility.Collapsed;
        ActivitiesPage.Visibility = Visibility.Collapsed; SettingsPage.Visibility = Visibility.Collapsed;
        page.Visibility = Visibility.Visible;
    }
    private void Overview_Click(object sender, RoutedEventArgs e) => ShowPage(OverviewPage);
    private void Appearance_Click(object sender, RoutedEventArgs e) => ShowPage(AppearancePage);
    private void Activities_Click(object sender, RoutedEventArgs e) => ShowPage(ActivitiesPage);
    private void Settings_Click(object sender, RoutedEventArgs e) => ShowPage(SettingsPage);
    private void ExpandIsland_Click(object sender, RoutedEventArgs e) => Runtime.Island.SetExpanded(true);
    private void Timer_Click(object sender, RoutedEventArgs e) { Runtime.Island.StartTimer(25); FooterStatus.Text = "Focus timer started"; }
    private void Stopwatch_Click(object sender, RoutedEventArgs e) { Runtime.Island.StartStopwatch(); FooterStatus.Text = "Stopwatch started"; }
    private void Media_Click(object sender, RoutedEventArgs e) { Runtime.Island.AddMedia(); FooterStatus.Text = "Media controls ready"; }
    private void PlayPause_Click(object sender, RoutedEventArgs e) => Runtime.Island.MediaKey(0xB3);
    private void NextTrack_Click(object sender, RoutedEventArgs e) => Runtime.Island.MediaKey(0xB0);
    private void PreviousTrack_Click(object sender, RoutedEventArgs e) => Runtime.Island.MediaKey(0xB1);
    private void DismissAll_Click(object sender, RoutedEventArgs e) { foreach (var item in Runtime.Island.Activities.ToList()) Runtime.Island.Remove(item.Key); }
    private void Clipboard_Click(object sender, RoutedEventArgs e)
    {
        try { var text = Clipboard.ContainsText() ? Clipboard.GetText() : "Clipboard is empty"; Runtime.Island.AddActivity("clipboard", "Clipboard", text.Length > 70 ? text[..70] + "…" : text, "\uE8C8"); }
        catch { FooterStatus.Text = "Clipboard is unavailable"; }
    }
    private void Notes_Click(object sender, RoutedEventArgs e) { ShowPage(SettingsPage); NoteBox.Focus(); }
    private void SaveNote_Click(object sender, RoutedEventArgs e) { Runtime.Settings.QuickNote = NoteBox.Text; Runtime.Store.Save(Runtime.Settings); FooterStatus.Text = "Note saved locally"; }
    private void ApplyAppearance_Click(object sender, RoutedEventArgs e)
    {
        Runtime.Settings.IslandOpacity = OpacitySlider.Value;
        Runtime.Settings.AnimationMode = ((ComboBoxItem)AnimationCombo.SelectedItem).Content?.ToString() ?? "Fluid";
        Runtime.Settings.AccentColor = AccentCombo.SelectedIndex switch { 1 => "#8CCBFF", 2 => "#D0D0D8", _ => "#BDA0F5" };
        Runtime.ApplySettings(); FooterStatus.Text = "Appearance applied";
    }
    private void OpacitySlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (IsLoaded && Runtime is not null) { Runtime.Settings.IslandOpacity = e.NewValue; Runtime.IslandWindow.ApplySettings(); }
    }
    private void SaveSettings_Click(object sender, RoutedEventArgs e)
    {
        Runtime.Settings.AutoCollapse = AutoCollapseCheck.IsChecked == true;
        Runtime.Settings.StartWithWindows = StartupCheck.IsChecked == true;
        Runtime.Settings.CustomVolumeHud = VolumeHudCheck.IsChecked == true;
        Runtime.Settings.VolumeStep = VolumeStepSlider.Value;
        Runtime.Settings.AutoCollapseSeconds = (int)CollapseDelaySlider.Value;
        Runtime.ApplySettings(); FooterStatus.Text = "Settings saved";
    }
    private static void OpenSettingsUri(string uri) { try { Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true }); } catch { } }
    private void Wifi_Click(object sender, RoutedEventArgs e) => OpenSettingsUri("ms-settings:network-wifi");
    private void Hotspot_Click(object sender, RoutedEventArgs e) => OpenSettingsUri("ms-settings:network-mobilehotspot");
    private void Bluetooth_Click(object sender, RoutedEventArgs e) => OpenSettingsUri("ms-settings:bluetooth");
    private void Sound_Click(object sender, RoutedEventArgs e) => OpenSettingsUri("ms-settings:sound");
    private void Notifications_Click(object sender, RoutedEventArgs e) => OpenSettingsUri("ms-settings:notifications");
    private void Recording_Click(object sender, RoutedEventArgs e) { Native.Hotkey(0x5B, 0x10, 0x52); FooterStatus.Text = "Windows screen recording shortcut requested"; }
    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { if (e.LeftButton == MouseButtonState.Pressed) DragMove(); }
    private void Minimize_Click(object sender, RoutedEventArgs e) => Hide();
    private void Close_Click(object sender, RoutedEventArgs e) => Hide();
}
