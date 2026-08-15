using System.Drawing;

namespace MouseRightClickGuard;

internal sealed class MonitorForm : Form
{
    private readonly MouseGuard guard;
    private readonly TextBox log;
    private readonly Label stats;
    private bool closing;

    public MonitorForm(MouseGuard guard)
    {
        this.guard = guard;

        Text = "Mouse Event Monitor";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(520, 420);

        stats = new Label { AutoSize = true, Location = new Point(15, 15) };
        log = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Location = new Point(15, 45),
            Size = new Size(490, 310)
        };

        var reset = new Button
        {
            Text = "Reset",
            Location = new Point(420, 365),
            Width = 85
        };
        reset.Click += (_, _) =>
        {
            guard.ResetDiagnostics();
            log.Clear();
            UpdateStats();
        };

        Controls.Add(stats);
        Controls.Add(log);
        Controls.Add(reset);

        guard.EventReceived += OnEvent;
        FormClosed += OnFormClosed;
        UpdateStats();
    }

    private void OnEvent(string message)
    {
        if (closing || IsDisposed || Disposing || !IsHandleCreated)
            return;

        try
        {
            BeginInvoke((MethodInvoker)(() =>
            {
                if (closing || IsDisposed || Disposing)
                    return;

                log.AppendText($"{DateTime.Now:HH:mm:ss.fff}  {message}{Environment.NewLine}");
                UpdateStats();
            }));
        }
        catch (ObjectDisposedException)
        {
            // The form is closing; no further diagnostic update is needed.
        }
        catch (InvalidOperationException)
        {
            // The form can be disposed between the state check and BeginInvoke.
        }
    }

    private void OnFormClosed(object? sender, FormClosedEventArgs e)
    {
        closing = true;
        guard.EventReceived -= OnEvent;
    }

    private void UpdateStats()
    {
        stats.Text =
            $"LEFT: {guard.LeftDownCount} down / {guard.LeftUpCount} up     " +
            $"RIGHT: {guard.RightDownCount} down / {guard.RightUpCount} up     " +
            $"BLOCKED: {guard.BlockedRightDownCount + guard.BlockedRightUpCount}";
    }
}
