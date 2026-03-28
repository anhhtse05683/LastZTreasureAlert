using System.Drawing;
using System.Windows.Forms;

namespace LastZTreasureAlert;

public sealed class AlertPopupForm : Form
{
    private readonly System.Windows.Forms.Timer _closeTimer;

    public AlertPopupForm(string message)
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.FromArgb(32, 32, 32);
        ForeColor = Color.White;
        Width = 340;
        Height = 100;

        Controls.Add(new Label
        {
            Left = 12,
            Top = 12,
            Width = 316,
            Height = 22,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Text = "Last Z Treasure Alert",
            ForeColor = Color.FromArgb(255, 220, 120)
        });

        Controls.Add(new Label
        {
            Left = 12,
            Top = 40,
            Width = 316,
            Height = 45,
            Font = new Font("Segoe UI", 9, FontStyle.Regular),
            Text = message
        });

        _closeTimer = new System.Windows.Forms.Timer { Interval = 5500 };
        _closeTimer.Tick += (_, _) =>
        {
            _closeTimer.Stop();
            Close();
        };

        Shown += (_, _) => _closeTimer.Start();
        Click += (_, _) => Close();
    }

    protected override bool ShowWithoutActivation => true;

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        var area = Screen.PrimaryScreen?.WorkingArea ?? Screen.FromControl(this).WorkingArea;
        Left = area.Right - Width - 12;
        Top = area.Bottom - Height - 12;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _closeTimer.Dispose();
        }

        base.Dispose(disposing);
    }
}
