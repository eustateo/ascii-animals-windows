using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new WallpaperContext());
    }
}

sealed class WallpaperContext : ApplicationContext
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string? cls, string? title);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string? cls, string? title);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc proc, IntPtr param);
    delegate bool EnumProc(IntPtr hwnd, IntPtr param);
    [DllImport("user32.dll")] static extern IntPtr SendMessageTimeout(IntPtr h, uint msg, IntPtr w, IntPtr l, uint flags, uint timeout, out IntPtr result);
    [DllImport("user32.dll")] static extern IntPtr SetParent(IntPtr child, IntPtr parent);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int height, uint flags);
    [DllImport("user32.dll")] static extern bool ScreenToClient(IntPtr h, ref Point point);
    readonly NotifyIcon tray;
    readonly List<(Form form, WebView2 web)> windows = new();
    readonly string settings = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ASCII Animals Desktop");
    string animal = "butterfly";
    static readonly string[] Animals = { "butterfly", "jellyfish", "dragonfly", "koi", "frog", "crane", "crab" };
    public WallpaperContext()
    {
        Directory.CreateDirectory(settings);
        var file = Path.Combine(settings, "animal.txt");
        if (File.Exists(file) && Animals.Contains(File.ReadAllText(file))) animal = File.ReadAllText(file);
        var menu = new ContextMenuStrip();
        foreach (var a in Animals) menu.Items.Add(char.ToUpper(a[0]) + a[1..], null, async (_, _) => { animal = a; File.WriteAllText(file, a); foreach (var (_, web) in windows) if (web.CoreWebView2 != null) await web.ExecuteScriptAsync($"document.querySelector('[data-animal=\"{a}\"]')?.click()"); });
        menu.Items.Add(new ToolStripSeparator());
        var startup = new ToolStripMenuItem("Start with Windows") { CheckOnClick = true };
        using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run")) startup.Checked = key?.GetValue("ASCII Animals Desktop") != null;
        startup.CheckedChanged += (_, _) => { using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"); if (startup.Checked) key.SetValue("ASCII Animals Desktop", "\"" + Application.ExecutablePath + "\""); else key.DeleteValue("ASCII Animals Desktop", false); };
        menu.Items.Add(startup);
        menu.Items.Add("Quit", null, (_, _) => ExitThread());
        tray = new NotifyIcon { Icon = SystemIcons.Application, Text = "ASCII Animals Desktop", ContextMenuStrip = menu, Visible = true };
        SystemEvents.DisplaySettingsChanged += DisplayChanged;
        // Start WebView2 after the WinForms message loop is running.
        var launch = new System.Windows.Forms.Timer { Interval = 100 };
        launch.Tick += (_, _) => { launch.Stop(); launch.Dispose(); BuildWindows(); };
        launch.Start();
    }
    void DisplayChanged(object? sender, EventArgs e) { if (windows.Count > 0) windows[0].form.BeginInvoke((Action)BuildWindows); }
    bool building;
    async void BuildWindows()
    {
        if (building) return;
        building = true;
        try
        {
            foreach (var (form, _) in windows) form.Dispose(); windows.Clear();
            var progman = FindWindow("Progman", null);
            if (progman != IntPtr.Zero)
                SendMessageTimeout(progman, 0x052C, IntPtr.Zero, IntPtr.Zero, 0, 1000, out _);

            // Newer Explorer versions can host the wallpaper window under Progman.
            var worker = progman == IntPtr.Zero ? IntPtr.Zero : FindWindowEx(progman, IntPtr.Zero, "WorkerW", null);
            if (worker == IntPtr.Zero)
            {
                // Older layouts put WorkerW after the top-level window with the desktop icons.
                EnumWindows((h, _) =>
                {
                    if (FindWindowEx(h, IntPtr.Zero, "SHELLDLL_DefView", null) == IntPtr.Zero)
                        return true;
                    worker = FindWindowEx(IntPtr.Zero, h, "WorkerW", null);
                    return worker == IntPtr.Zero;
                }, IntPtr.Zero);
            }
            if (worker == IntPtr.Zero) { MessageBox.Show("Could not find the Windows desktop. Restart Explorer and try again.", "ASCII Animals Desktop"); ExitThread(); return; }
            foreach (var screen in Screen.AllScreens)
            {
                var form = new Form { Text = "ASCII Animals Wallpaper", FormBorderStyle = FormBorderStyle.None, ShowInTaskbar = false, Bounds = screen.Bounds };
                var web = new WebView2
                {
                    Dock = DockStyle.Fill,
                    DefaultBackgroundColor = Color.Black,
                    CreationProperties = new CoreWebView2CreationProperties
                    {
                        UserDataFolder = Path.Combine(settings, "WallpaperWebView2")
                    }
                };
                form.TopLevel = false;
                SetParent(form.Handle, worker);
                PositionWallpaper(form, worker, screen.Bounds);
                form.Controls.Add(web);
                form.Show();
                windows.Add((form, web));
                try {
                    await web.EnsureCoreWebView2Async();
                    PositionWallpaper(form, worker, screen.Bounds);
                    web.CoreWebView2.NavigationCompleted += async (_, _) => await web.ExecuteScriptAsync($"document.querySelector('[data-animal=\"{animal}\"]')?.click()");
                    web.Source = new Uri(Path.Combine(AppContext.BaseDirectory, "Scene", "newtab.html"));
                } catch (Exception ex) { MessageBox.Show("WebView2 could not start: " + ex.Message, "ASCII Animals Desktop"); }
            }
        }
        finally
        {
            building = false;
        }
    }
    static void PositionWallpaper(Form form, IntPtr worker, Rectangle monitor)
    {
        var origin = monitor.Location;
        if (ScreenToClient(worker, ref origin))
            SetWindowPos(form.Handle, IntPtr.Zero, origin.X, origin.Y, monitor.Width, monitor.Height, 0x0010 | 0x0004);
    }

    protected override void ExitThreadCore() { SystemEvents.DisplaySettingsChanged -= DisplayChanged; tray.Visible = false; tray.Dispose(); foreach (var (form, _) in windows) form.Dispose(); base.ExitThreadCore(); }
}
