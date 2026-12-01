# Windows installation

For 64-bit Intel or AMD computers running Windows 10 or 11:

1. Open the repository on GitHub and sign in to download the build artifact.
2. Select **Actions**, then **Build Windows app**.
3. Open the most recent successful run (marked with a green check).
4. Under **Artifacts**, select **ASCII-Animals-Windows-x64** to download it.
5. Open your Downloads folder, right-click the downloaded ZIP, and select **Extract All**. Choose a permanent location and select **Extract**.
6. Open the extracted folder and double-click **AsciiAnimals.exe**. Keep all of the extracted files together.
7. Find the app icon in the system tray near the clock. Right-click it to select an animal, enable startup, or quit.

The app is unsigned, so Windows may display a warning. Microsoft Edge WebView2 Runtime is required; it is normally present on Windows 11. If the artifact is missing or expired, ask the owner for a fresh build. To uninstall, disable startup from the tray menu, quit the app, and delete the extracted folder.

