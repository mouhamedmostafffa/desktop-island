using System.Runtime.InteropServices;
using System.Windows.Threading;
using NAudio.CoreAudioApi;

namespace DynamicIsland.Desktop.Services;

public sealed class VolumeController : IDisposable
{
    private const int WhKeyboardLl = 13;
    private const int WmKeyDown = 0x0100, WmKeyUp = 0x0101, WmSysKeyDown = 0x0104, WmSysKeyUp = 0x0105;
    private const int VkVolumeDown = 0xAE, VkVolumeUp = 0xAF;
    private delegate IntPtr HookProc(int code, IntPtr wParam, IntPtr lParam);
    [StructLayout(LayoutKind.Sequential)] private struct KbdLl { public uint VkCode, ScanCode, Flags, Time; public IntPtr ExtraInfo; }
    [DllImport("user32.dll", SetLastError = true)] private static extern IntPtr SetWindowsHookEx(int idHook, HookProc callback, IntPtr module, uint threadId);
    [DllImport("user32.dll", SetLastError = true)] private static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")] private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr wParam, IntPtr lParam);
    [DllImport("kernel32.dll", CharSet = CharSet.Auto)] private static extern IntPtr GetModuleHandle(string? name);

    private readonly HookProc _proc;
    private readonly DispatcherTimer _repeat;
    private MMDeviceEnumerator? _enumerator;
    private MMDevice? _device;
    private IntPtr _hook;
    private int _direction;
    private bool _holding;
    private readonly Action<float> _onVolume;
    private float _lastLevel = 0.5f;
    public float Step { get; set; } = 0.018f;
    public bool IsEnabled => _hook != IntPtr.Zero;

    public VolumeController(Action<float> onVolume)
    {
        _onVolume = onVolume;
        _proc = HookCallback;
        _repeat = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(85) };
        _repeat.Tick += (_, _) => Change(_direction);
        TryReadVolume();
    }

    public void SetEnabled(bool enabled)
    {
        if (enabled && _hook == IntPtr.Zero)
        {
            try
            {
                _enumerator ??= new MMDeviceEnumerator();
                _device ??= _enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                _hook = SetWindowsHookEx(WhKeyboardLl, _proc, GetModuleHandle(null), 0);
                if (_hook == IntPtr.Zero) throw new InvalidOperationException("Unable to install the volume-key hook.");
                TryReadVolume();
            }
            catch
            {
                if (_hook != IntPtr.Zero) UnhookWindowsHookEx(_hook);
                _hook = IntPtr.Zero;
                throw;
            }
        }
        else if (!enabled && _hook != IntPtr.Zero)
        {
            _repeat.Stop(); _holding = false; _direction = 0;
            UnhookWindowsHookEx(_hook); _hook = IntPtr.Zero;
        }
    }

    private IntPtr HookCallback(int code, IntPtr wParam, IntPtr lParam)
    {
        if (code >= 0)
        {
            var msg = wParam.ToInt32();
            var key = Marshal.PtrToStructure<KbdLl>(lParam).VkCode;
            if (key is VkVolumeUp or VkVolumeDown)
            {
                var direction = key == VkVolumeUp ? 1 : -1;
                if (msg is WmKeyDown or WmSysKeyDown)
                {
                    if (!_holding || _direction != direction)
                    {
                        _holding = true; _direction = direction; Change(direction); _repeat.Start();
                    }
                    return new IntPtr(1);
                }
                if (msg is WmKeyUp or WmSysKeyUp)
                {
                    if (_direction == direction) { _holding = false; _direction = 0; _repeat.Stop(); }
                    return new IntPtr(1);
                }
            }
        }
        return CallNextHookEx(_hook, code, wParam, lParam);
    }

    private void TryReadVolume()
    {
        try
        {
            _enumerator ??= new MMDeviceEnumerator();
            _device ??= _enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            _lastLevel = _device.AudioEndpointVolume.MasterVolumeLevelScalar;
        }
        catch { }
    }

    private void Change(int direction)
    {
        try
        {
            _enumerator ??= new MMDeviceEnumerator();
            _device ??= _enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            _lastLevel = Math.Clamp(_device.AudioEndpointVolume.MasterVolumeLevelScalar + direction * Math.Clamp(Step, 0.005f, 0.08f), 0f, 1f);
            _device.AudioEndpointVolume.MasterVolumeLevelScalar = _lastLevel;
            _onVolume(_lastLevel);
        }
        catch { _onVolume(_lastLevel); }
    }

    public void Dispose()
    {
        SetEnabled(false);
        _device?.Dispose(); _enumerator?.Dispose();
    }
}
