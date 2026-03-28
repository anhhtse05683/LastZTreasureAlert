using System.Drawing;

namespace LastZTreasureAlert;

public static class TemplateMatcher
{
    public static double Similarity(Bitmap a, Bitmap b, int sampleStep = 2)
    {
        // If window was resized since template capture, allow size mismatch by resizing
        // the "current" image to the template size before comparing.
        if (a.Width != b.Width || a.Height != b.Height)
        {
            using var bResized = ResizeBitmap(b, a.Width, a.Height);
            return SimilaritySameSize(a, bResized, sampleStep);
        }

        return SimilaritySameSize(a, b, sampleStep);
    }

    private static double SimilaritySameSize(Bitmap a, Bitmap b, int sampleStep)
    {
        long total = 0;
        long max = 0;

        for (var y = 0; y < a.Height; y += sampleStep)
        {
            for (var x = 0; x < a.Width; x += sampleStep)
            {
                var ca = a.GetPixel(x, y);
                var cb = b.GetPixel(x, y);

                total += Math.Abs(ca.R - cb.R);
                total += Math.Abs(ca.G - cb.G);
                total += Math.Abs(ca.B - cb.B);
                max += 255 * 3;
            }
        }

        if (max == 0)
        {
            return 0;
        }

        var diff = (double)total / max;
        return 1.0 - diff;
    }

    private static Bitmap ResizeBitmap(Bitmap src, int width, int height)
    {
        var dst = new Bitmap(width, height, src.PixelFormat);
        using var g = Graphics.FromImage(dst);
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
        g.DrawImage(src, new Rectangle(0, 0, width, height));
        return dst;
    }
}
