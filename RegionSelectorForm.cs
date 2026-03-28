using System.Drawing;
using System.Windows.Forms;

namespace LastZTreasureAlert;

public sealed class RegionSelectorForm : Form
{
    private Point _start;
    private Point _current;
    private bool _dragging;

    public Rectangle SelectedRegion { get; private set; }

    public RegionSelectorForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = SystemInformation.VirtualScreen;
        TopMost = true;
        DoubleBuffered = true;
        Cursor = Cursors.Cross;
        BackColor = Color.Black;
        Opacity = 0.25;
        KeyPreview = true;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        _dragging = true;
        _start = e.Location;
        _current = e.Location;
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!_dragging)
        {
            return;
        }

        _current = e.Location;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (!_dragging || e.Button != MouseButtons.Left)
        {
            return;
        }

        _dragging = false;
        _current = e.Location;
        var local = Normalize(_start, _current);
        SelectedRegion = new Rectangle(
            local.X + Bounds.X,
            local.Y + Bounds.Y,
            local.Width,
            local.Height);

        DialogResult = SelectedRegion.Width > 5 && SelectedRegion.Height > 5
            ? DialogResult.OK
            : DialogResult.Cancel;
        Close();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode != Keys.Escape)
        {
            return;
        }

        DialogResult = DialogResult.Cancel;
        Close();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (!_dragging)
        {
            return;
        }

        var rect = Normalize(_start, _current);
        using var pen = new Pen(Color.Lime, 2);
        using var brush = new SolidBrush(Color.FromArgb(60, Color.Lime));
        e.Graphics.FillRectangle(brush, rect);
        e.Graphics.DrawRectangle(pen, rect);
    }

    private static Rectangle Normalize(Point p1, Point p2)
    {
        var x = Math.Min(p1.X, p2.X);
        var y = Math.Min(p1.Y, p2.Y);
        var w = Math.Abs(p1.X - p2.X);
        var h = Math.Abs(p1.Y - p2.Y);
        return new Rectangle(x, y, w, h);
    }
}
