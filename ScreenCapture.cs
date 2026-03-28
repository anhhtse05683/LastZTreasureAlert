using System.Drawing;
using System.Drawing.Imaging;

namespace LastZTreasureAlert;

public static class ScreenCapture
{
    public static Bitmap Capture(Rectangle region)
    {
        var bmp = new Bitmap(region.Width, region.Height, PixelFormat.Format24bppRgb);
        using var g = Graphics.FromImage(bmp);
        g.CopyFromScreen(region.Location, Point.Empty, region.Size);
        return bmp;
    }

    public static bool TryCapture(
        Rectangle absoluteRegion,
        RectangleF relativeRegion,
        bool useRelativeRegion,
        bool useWindowCapture,
        string windowTitle,
        bool useAdbCapture,
        string adbPath,
        string adbDeviceSerial,
        out Bitmap? bmp)
    {
        bmp = null;
        if (absoluteRegion.Width <= 0 || absoluteRegion.Height <= 0)
        {
            return false;
        }

        if (useAdbCapture && AdbCapture.TryCaptureFullScreen(adbPath, adbDeviceSerial, out var adbImage))
        {
            using (adbImage)
            {
                var sourceBounds = new Rectangle(Point.Empty, adbImage!.Size);
                var targetRegion = useRelativeRegion
                    ? ToAbsoluteRegion(relativeRegion, sourceBounds.Size)
                    : absoluteRegion;

                if (targetRegion.X < 0 || targetRegion.Y < 0 || targetRegion.Right > sourceBounds.Right || targetRegion.Bottom > sourceBounds.Bottom)
                {
                    return false;
                }

                bmp = adbImage.Clone(targetRegion, PixelFormat.Format24bppRgb);
                return true;
            }
        }

        if (useWindowCapture && WindowCapture.TryCaptureWindow(windowTitle, out var windowImage, out var windowBounds))
        {
            using (windowImage)
            {
                var relative = useRelativeRegion
                    ? ToAbsoluteRegion(relativeRegion, windowImage!.Size)
                    : new Rectangle(
                        absoluteRegion.X - windowBounds.X,
                        absoluteRegion.Y - windowBounds.Y,
                        absoluteRegion.Width,
                        absoluteRegion.Height);

                var sourceBounds = new Rectangle(Point.Empty, windowImage!.Size);
                if (relative.X < 0 || relative.Y < 0 || relative.Right > sourceBounds.Right || relative.Bottom > sourceBounds.Bottom)
                {
                    return false;
                }

                bmp = windowImage.Clone(relative, PixelFormat.Format24bppRgb);
                return true;
            }
        }

        try
        {
            bmp = Capture(absoluteRegion);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static Rectangle ToAbsoluteRegion(RectangleF relativeRegion, Size sourceSize)
    {
        var x = (int)Math.Round(relativeRegion.X * sourceSize.Width);
        var y = (int)Math.Round(relativeRegion.Y * sourceSize.Height);
        var w = (int)Math.Round(relativeRegion.Width * sourceSize.Width);
        var h = (int)Math.Round(relativeRegion.Height * sourceSize.Height);

        return new Rectangle(x, y, w, h);
    }
}
