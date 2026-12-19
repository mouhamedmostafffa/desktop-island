using System.Net.NetworkInformation;

namespace DynamicIsland.Desktop.Services;

public sealed class NetworkMonitor : IDisposable
{
    private readonly System.Threading.Timer _timer;
    private long _lastBytes;
    public event EventHandler<string>? Updated;
    public NetworkMonitor() { _lastBytes = ReadBytes(); _timer = new Timer(_ => Tick(), null, 1000, 1000); }
    private static long ReadBytes() => NetworkInterface.GetAllNetworkInterfaces().Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback).Sum(n => { try { return (long)n.GetIPv4Statistics().BytesReceived + (long)n.GetIPv4Statistics().BytesSent; } catch { return 0L; } });
    private void Tick()
    {
        var now = ReadBytes(); var speed = Math.Max(0, now - Interlocked.Exchange(ref _lastBytes, now));
        var text = speed >= 1024 * 1024 ? $"{speed / 1024d / 1024d:0.0} MB/s" : $"{speed / 1024d:0} KB/s";
        Updated?.Invoke(this, text);
    }
    public void Dispose() => _timer.Dispose();
}
