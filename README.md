# ASCII Animals Desktop for Windows

Animated animal scenes behind your desktop icons. This Windows edition contains the animal scenes; photo wallpapers and ChatGPT animation from the Mac app are not included.

## Install

On an Intel or AMD 64-bit Windows 10 or 11 laptop, open this private repository on GitHub, select **Actions**, open a successful **Build Windows app** run, and download **ASCII-Animals-Windows-x64**. Extract the entire ZIP to a permanent folder and run **AsciiAnimals.exe**. Keep all extracted files together. Microsoft Edge WebView2 Runtime is required (normally already installed on Windows 11). The app is unsigned, so Windows may show a warning.

Right-click the app icon in the system tray to choose an animal, enable startup, or quit. Settings are saved under Local AppData. To uninstall, disable startup in the tray menu, quit, and delete the extracted folder.

Build from source on Windows with .NET 8 SDK: `dotnet publish -c Release -r win-x64 --self-contained true -o publish`.
