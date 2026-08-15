using System.Drawing;

namespace MouseRightClickGuard;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new GuardApplicationContext());
    }
}

internal sealed class GuardApplicationContext : ApplicationContext
{
    private readonly NotifyIcon tray;
    private readonly MouseGuard guard;
    private readonly ToolStripMenuItem enabledItem;
    private readonly ToolStripMenuItem windowItem;
    private bool disposed;

    public GuardApplicationContext()
    {
        guard = new MouseGuard
        {
            ProtectionMs = MouseGuard.DefaultProtectionMs,
            Enabled = true
        };

        var menu = new ContextMenuStrip();

        enabledItem = new ToolStripMenuItem("Guard enabled")
        {
            Checked = true,
            CheckOnClick = true
        };
        enabledItem.CheckedChanged += (_, _) => guard.Enabled = enabledItem.Checked;

        windowItem = new ToolStripMenuItem(GetProtectionWindowText());
        windowItem.Click += ShowSettings;

        var monitorItem = new ToolStripMenuItem("Mouse event monitor");
        monitorItem.Click += ShowMonitor;

        var aboutItem = new ToolStripMenuItem("About");
        aboutItem.Click += (_, _) => MessageBox.Show(
            "Mouse Right-Click Guard\n\n" +
            "Blocks accidental right-button DOWN and UP events while a left-button press is active " +
            "and for a short period after it.\n\n" +
            $"Default protection: {MouseGuard.DefaultProtectionMs} ms.\n\n" +
            "Built by Celestial Orion.",
            "Mouse Right-Click Guard",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        var exitItem = new ToolStripMenuItem("Exit");
        exitItem.Click += (_, _) => ExitApplication();

        menu.Items.Add(enabledItem);
        menu.Items.Add(windowItem);
        menu.Items.Add(monitorItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(aboutItem);
        menu.Items.Add(exitItem);

        tray = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Mouse Right-Click Guard",
            Visible = true,
            ContextMenuStrip = menu
        };

        Application.ApplicationExit += OnApplicationExit;
    }

    private string GetProtectionWindowText() => $"Protection window: {guard.ProtectionMs} ms";

    private void ShowSettings(object? sender, EventArgs e)
    {
        using var form = new SettingsForm(guard.ProtectionMs);
        if (form.ShowDialog() == DialogResult.OK)
        {
            guard.ProtectionMs = form.Value;
            windowItem.Text = GetProtectionWindowText();
        }
    }

    private void ShowMonitor(object? sender, EventArgs e)
    {
        using var form = new MonitorForm(guard);
        form.ShowDialog();
    }

    private void OnApplicationExit(object? sender, EventArgs e) => DisposeResources();

    private void ExitApplication()
    {
        DisposeResources();
        ExitThread();
    }

    private void DisposeResources()
    {
        if (disposed)
            return;

        disposed = true;
        Application.ApplicationExit -= OnApplicationExit;
        guard.Dispose();
        tray.Visible = false;
        tray.Dispose();
    }
}
