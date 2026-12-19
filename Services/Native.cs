using System.Runtime.InteropServices;

namespace DynamicIsland.Desktop.Services;

internal static class Native
{
    [DllImport("user32.dll")]
    private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
    public static void MediaKey(byte key) => keybd_event(key, 0, 0x0001, UIntPtr.Zero);
    public static void Hotkey(params byte[] keys)
    {
        foreach (var key in keys) keybd_event(key, 0, 0, UIntPtr.Zero);
        for (var i = keys.Length - 1; i >= 0; i--) keybd_event(keys[i], 0, 0x0002, UIntPtr.Zero);
    }
}
