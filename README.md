# TOJI Dynamic Island Desktop

A Windows 11 desktop companion inspired by the Android Dynamic Island project. Built with C# / WPF for .NET 8.

## Included in this desktop starter

- Always-on-top, top-centre island with compact and expanded states (drag the header to reposition).
- Adaptive width/height based on the number of concurrent activities.
- Multiple simultaneous activities: focus timer, stopwatch, media-key controls, clipboard preview, and best-effort microphone/camera indicators.
- Fluid, Snappy, Gentle, Bounce, Elastic and Glide motion presets.
- Independent vertical volume HUD (not inside the island). When enabled, a low-level keyboard hook intercepts volume up/down keys and changes the Windows master endpoint volume through NAudio. Holding a volume key repeats the change.
- Wi-Fi, Bluetooth, Mobile Hotspot, Sound and Notifications quick links to Windows Settings.
- Windows screen recording shortcut (Win+Shift+R).
- System-tray menu, local JSON settings, optional Windows startup registration, and local quick note.

## Build on Windows 11

1. Install the .NET 8 SDK (Desktop development / WPF workload is not required when using the CLI SDK).
2. Open this folder in Visual Studio 2022 or run:

   ```powershell
   dotnet restore
   dotnet build -c Release
   dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
   ```

3. The publish output will be under `bin/Release/net8.0-windows/win-x64/publish/`.

## Notes and limitations

- The volume-key replacement is optional and off by default. Enabling it installs a process-wide low-level keyboard hook while the app is running. Exit the app or disable the option to restore normal Windows volume-key handling.
- Camera/microphone detection is best-effort using Windows capability usage timestamps. Windows can delay, limit, or hide those values; the Windows privacy indicators remain authoritative.
- Wi-Fi, Bluetooth and Mobile Hotspot buttons open the matching Windows Settings page. They do not silently change protected system settings.
- Screen recording opens the Windows `Win+Shift+R` Snipping Tool shortcut; the app does not record the screen itself.
- Current media metadata is not read. Playback buttons send standard media keys, allowing compatible players to respond.
- The app does not bypass the Windows lock screen or display protected content over it.

## Configuration

Settings are stored in `%AppData%\TOJI\DynamicIsland\settings.json`.
