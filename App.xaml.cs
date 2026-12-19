using System.Windows;

namespace DynamicIsland.Desktop;

public partial class App : Application
{
    public AppRuntime Runtime { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        Runtime = new AppRuntime();
        Runtime.Start();
        var main = new MainWindow();
        MainWindow = main;
        main.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Runtime?.Dispose();
        base.OnExit(e);
    }
}
