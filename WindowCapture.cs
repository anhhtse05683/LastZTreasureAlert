using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace LastZTreasureAlert;

public static class WindowCapture
{
    private const uint PW_RENDERFULLCONTENT = 0x00000002;

    public static IReadOnlyList<string> ListVisibleWindowTitles()
    {
        var titles = new List<string>();
        EnumWindows((hWnd, _) =>
        {
            if (!IsWindowVisible(hWnd))
            {
                return true;
            }

            var text = GetWindowTitle(hWnd).Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                return true;
            }

            titles.Add(text);
            return true;
        }, IntPtr.Zero);

        return titles
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(t => t, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static bool TryGetWindowBounds(string titleContains, out Rectangle windowBounds)
    {
        windowBounds = Rectangle.Empty;
        if (string.IsNullOrWhiteSpace(titleContains))
        {
            return false;
        }

        var hwnd = FindWindowByTitleContains(titleContains);
        if (hwnd == IntPtr.Zero)
        {
            return false;
        }

        if (!GetWindowRect(hwnd, out var rect))
        {
            return false;
        }

        var width = rect.Right - rect.Left;
        var height = rect.Bottom - rect.Top;
        if (width <= 0 || height <= 0)
        {
            return false;
        }

        windowBounds = new Rectangle(rect.Left, rect.Top, width, height);
        return true;
    }

    public static bool TryCaptureWindow(string titleContains, out Bitmap? image, out Rectangle windowBounds)
    {
        image = null;
        windowBounds = Rectangle.Empty;

        if (!TryGetWindowBounds(titleContains, out windowBounds))
        {
            return false;
        }

        var hwnd = FindWindowByTitleContains(titleContains);
        var width = windowBounds.Width;
        var height = windowBounds.Height;

        var bmp = new Bitmap(width, height);
        using var g = Graphics.FromImage(bmp);
        var hdc = g.GetHdc();
        try
        {
            var ok = PrintWindow(hwnd, hdc, PW_RENDERFULLCONTENT) || PrintWindow(hwnd, hdc, 0);
            if (!ok)
            {
                bmp.Dispose();
                return false;
            }
        }
        finally
        {
            g.ReleaseHdc(hdc);
        }

        image = bmp;
        return true;
    }

    private static IntPtr FindWindowByTitleContains(string titleContains)
    {
        var best = IntPtr.Zero;
        EnumWindows((hWnd, _) =>
        {
            var text = GetWindowTitle(hWnd);
            if (text.IndexOf(titleContains, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                best = hWnd;
                return false;
            }

            return true;
        }, IntPtr.Zero);

        return best;
    }

    private static string GetWindowTitle(IntPtr hwnd)
    {
        var length = GetWindowTextLength(hwnd);
        if (length == 0)
        {
            return string.Empty;
        }

        var sb = new StringBuilder(length + 1);
        GetWindowText(hwnd, sb, sb.Capacity);
        return sb.ToString();
    }

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetWindowTextLength(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint nFlags);

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }
}
