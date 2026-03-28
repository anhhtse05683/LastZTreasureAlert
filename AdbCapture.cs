using System.Diagnostics;
using System.Drawing;

namespace LastZTreasureAlert;

public static class AdbCapture
{
    public static bool TryCaptureFullScreen(string adbPath, string deviceSerial, out Bitmap? bmp)
    {
        bmp = null;
        if (string.IsNullOrWhiteSpace(adbPath))
        {
            return false;
        }

        var args = string.IsNullOrWhiteSpace(deviceSerial)
            ? "exec-out screencap -p"
            : $"-s \"{deviceSerial}\" exec-out screencap -p";

        try
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = adbPath,
                Arguments = args,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = false,
                CreateNoWindow = true
            };

            process.Start();
            using var ms = new MemoryStream();
            process.StandardOutput.BaseStream.CopyTo(ms);

            if (!process.WaitForExit(8000))
            {
                try { process.Kill(); } catch { }
                return false;
            }

            if (process.ExitCode != 0 || ms.Length < 8)
            {
                return false;
            }

            var bytes = ms.ToArray();
            var fixedBytes = NormalizeAdbPng(bytes);

            using var imageStream = new MemoryStream(fixedBytes);
            using var temp = new Bitmap(imageStream);
            bmp = new Bitmap(temp);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static byte[] NormalizeAdbPng(byte[] data)
    {
        // Some adb builds may output CRLF for PNG rows on Windows.
        var normalized = new List<byte>(data.Length);
        for (var i = 0; i < data.Length; i++)
        {
            if (i + 2 < data.Length && data[i] == 0x0D && data[i + 1] == 0x0D && data[i + 2] == 0x0A)
            {
                normalized.Add(0x0D);
                normalized.Add(0x0A);
                i += 2;
                continue;
            }

            normalized.Add(data[i]);
        }

        return normalized.ToArray();
    }
}
