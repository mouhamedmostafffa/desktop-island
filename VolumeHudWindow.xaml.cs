using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace DynamicIsland.Desktop;

public partial class VolumeHudWindow : Window
{
    private readonly DispatcherTimer _hide = new() { Interval = TimeSpan.FromMilliseconds(950) };
    public VolumeHudWindow()
    {
        InitializeComponent();
        Left = 18; Top = Math.Max(30, (SystemParameters.PrimaryScreenHeight - Height) / 2);
        _hide.Tick += (_, _) => { _hide.Stop(); BeginAnimation(OpacityProperty, new DoubleAnimation(Opacity, 0, TimeSpan.FromMilliseconds(180))); };
    }
    public void ShowLevel(float value)
    {
        Dispatcher.Invoke(() =>
        {
            var level = Math.Clamp(value, 0f, 1f);
            LevelFill.BeginAnimation(HeightProperty, new DoubleAnimation(LevelFill.Height, Math.Max(3, 112 * level), TimeSpan.FromMilliseconds(90)));
            if (!IsVisible) Show();
            BeginAnimation(OpacityProperty, new DoubleAnimation(Opacity, 1, TimeSpan.FromMilliseconds(100)));
            _hide.Stop(); _hide.Start();
        });
    }
}
