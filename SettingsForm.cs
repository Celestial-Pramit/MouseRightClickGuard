using System.Drawing;

namespace MouseRightClickGuard;

internal sealed class SettingsForm : Form
{
    private readonly NumericUpDown number;

    public int Value => (int)number.Value;

    public SettingsForm(int current)
    {
        Text = "Protection Window";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(350, 170);

        Controls.Add(new Label
        {
            Text = "Suppress accidental RIGHT clicks for:",
            AutoSize = true,
            Location = new Point(18, 18)
        });

        number = new NumericUpDown
        {
            Minimum = 50,
            Maximum = 1000,
            Increment = 10,
            Value = Math.Clamp(current, 50, 1000),
            Location = new Point(18, 50),
            Width = 110
        };
        Controls.Add(number);

        Controls.Add(new Label
        {
            Text = "Recommended: 250-400 ms",
            AutoSize = true,
            Location = new Point(145, 54)
        });

        var apply = new Button
        {
            Text = "Apply",
            DialogResult = DialogResult.OK,
            Location = new Point(245, 120),
            Width = 85
        };
        Controls.Add(apply);
        AcceptButton = apply;
    }
}
