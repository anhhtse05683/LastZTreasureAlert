using System.Drawing;
using System.Text.Json;

namespace LastZTreasureAlert;

public sealed class AppSettings
{
    public Rectangle ChatRegion { get; set; }
    public RectangleF ChatRegionRelative { get; set; }
    public double ChatThreshold { get; set; } = 0.9;
    public int ScanIntervalMs { get; set; } = 1000;
    public int CooldownSeconds { get; set; } = 20;
    public bool UseRelativeRegions { get; set; } = true;
    public bool UseBackgroundWindowCapture { get; set; }
    public string GameWindowTitle { get; set; } = "Last Z";
    public bool UseAdbCapture { get; set; }
    public string AdbPath { get; set; } = "adb";
    public string AdbDeviceSerial { get; set; } = string.Empty;
    public int AlertSoundRepeatCount { get; set; } = 3;
    public int AlertSoundVolumePercent { get; set; } = 80;

    public static string AppFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LastZTreasureAlert");

    public static string SettingsPath => Path.Combine(AppFolder, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                return new AppSettings();
            }

            var json = File.ReadAllText(SettingsPath);
            var loaded = JsonSerializer.Deserialize<AppSettings>(json);
            return loaded ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void Save()
    {
        var folder = Path.GetDirectoryName(SettingsPath);
        if (!string.IsNullOrWhiteSpace(folder))
        {
            Directory.CreateDirectory(folder);
        }

        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(SettingsPath, json);
    }
}
