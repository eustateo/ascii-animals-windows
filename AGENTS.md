# Repository Guidelines

## Structure and development

`Program.cs` hosts the Windows Forms application; `Scene/` contains its HTML, CSS, JavaScript, and assets. The project is defined in `AsciiAnimals.csproj`. `Windows/` and `Mac/` contain user-facing platform instructions. GitHub Actions builds the Windows artifact using `.github/workflows/windows.yml`.

On Windows, install the .NET 8 SDK and run `dotnet publish AsciiAnimals.csproj -c Release -r win-x64 --self-contained true -o publish` to build a distributable folder. Run `publish/AsciiAnimals.exe` to check it. Edge WebView2 Runtime is required.

## Style and testing

Follow the existing style: two-space indentation in scene files, camelCase JavaScript identifiers, and uppercase constants. Preserve embedded sprite data unless the task requires changing it. No automated test suite is currently present. Manually check the changed behavior, tray controls, startup settings, and scene rendering as appropriate. Do not commit WebView2 user data or generated build output.

## Contributions

Use concise, descriptive commit subjects, consistent with the existing history. Describe changes and validation in pull requests, link relevant issues, and include screenshots for visual changes. Do not claim Mac support without a tested Mac build.
