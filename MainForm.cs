using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;

namespace LastZTreasureAlert;

public sealed class MainForm : Form
{
    private readonly AppSettings _settings;
    private readonly System.Windows.Forms.Timer _scanTimer;
    private readonly NotifyIcon _notifyIcon;

    private Bitmap? _chatTemplate;
    private DateTime _lastAlertAt = DateTime.MinValue;

    private readonly Label _statusLabel = new() { AutoSize = true, Left = 20, Top = 20, Width = 520 };
    private readonly Label _chatRegionLabel = new() { AutoSize = true, Left = 20, Top = 50, Width = 520 };
    private readonly Button _chatRegionButton = new() { Left = 20, Top = 75, Width = 460, Height = 30, Text = "Chọn vùng chat" };
    private readonly Button _captureTemplateButton = new() { Left = 20, Top = 115, Width = 460, Height = 30, Text = "Chụp template từ vùng đã chọn" };
    private readonly Button _openTemplateFolderButton = new() { Left = 20, Top = 150, Width = 460, Height = 30, Text = "Mở thư mục template" };
    private readonly Button _startButton = new() { Left = 20, Top = 190, Width = 220, Height = 30, Text = "Bắt đầu quét" };
    private readonly Button _stopButton = new() { Left = 260, Top = 190, Width = 220, Height = 30, Text = "Dừng quét", Enabled = false };
    private readonly NumericUpDown _cooldownInput = new() { Left = 20, Top = 240, Width = 100, Height = 30, Minimum = 1, Maximum = 120 };
    private readonly NumericUpDown _intervalInput = new() { Left = 170, Top = 240, Width = 100, Height = 30, Minimum = 300, Maximum = 5000, Increment = 100 };
    private readonly NumericUpDown _chatThresholdInput = new() { Left = 320, Top = 240, Width = 90, Height = 30, DecimalPlaces = 2, Minimum = 0.5M, Maximum = 1.0M, Increment = 0.01M };
    private readonly CheckBox _backgroundCaptureCheck = new() { Left = 20, Top = 275, Width = 200, Text = "Quét khi minimize (thử nghiệm)" };
    private readonly ComboBox _windowTitleCombo = new() { Left = 230, Top = 273, Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _refreshWindowsButton = new() { Left = 425, Top = 272, Width = 55, Height = 26, Text = "Tai" };
    private readonly CheckBox _relativeRegionCheck = new() { Left = 230, Top = 310, Width = 250, Text = "Vùng tương đối theo cửa sổ game" };
    private readonly CheckBox _adbCaptureCheck = new() { Left = 20, Top = 310, Width = 220, Text = "Quét bằng ADB (ưu tiên)" };
    private readonly TextBox _adbPathInput = new() { Left = 20, Top = 370, Width = 280 };
    private readonly TextBox _adbSerialInput = new() { Left = 310, Top = 370, Width = 170 };
    private readonly NumericUpDown _soundRepeatInput = new() { Left = 120, Top = 398, Width = 55, Height = 28, Minimum = 1, Maximum = 10 };
    private readonly NumericUpDown _soundVolumeInput = new() { Left = 300, Top = 398, Width = 60, Height = 28, Minimum = 0, Maximum = 100 };
    private readonly Button _soundTestButton = new() { Left = 20, Top = 420, Width = 460, Height = 30, Text = "Test âm thanh alert" };

    public MainForm()
    {
        Text = "Last Z Treasure Alert";
        Width = 540;
        Height = 500;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        _settings = AppSettings.Load();
        _scanTimer = new System.Windows.Forms.Timer();
        _scanTimer.Tick += ScanTimerOnTick;
        _notifyIcon = new NotifyIcon
        {
            Icon = SystemIcons.Information,
            Text = "Last Z Treasure Alert",
            Visible = true
        };

        _cooldownInput.Value = Math.Clamp(_settings.CooldownSeconds, 1, 120);
        _intervalInput.Value = _settings.ScanIntervalMs;
        _chatThresholdInput.Value = (decimal)_settings.ChatThreshold;
        _backgroundCaptureCheck.Checked = _settings.UseBackgroundWindowCapture;
        _relativeRegionCheck.Checked = _settings.UseRelativeRegions;
        _adbCaptureCheck.Checked = _settings.UseAdbCapture;
        _adbPathInput.Text = _settings.AdbPath;
        _adbSerialInput.Text = _settings.AdbDeviceSerial;
        _soundRepeatInput.Value = Math.Clamp(_settings.AlertSoundRepeatCount, 1, 10);
        _soundVolumeInput.Value = Math.Clamp(_settings.AlertSoundVolumePercent, 0, 100);
        LoadWindowTitles();
        SelectWindowTitle(_settings.GameWindowTitle);

        LoadTemplatesFromDisk();

        Controls.AddRange([
            _statusLabel,
            _chatRegionLabel,
            _chatRegionButton,
            _captureTemplateButton,
            _openTemplateFolderButton,
            _startButton,
            _stopButton,
            new Label { Left = 20, Top = 220, Text = "Cooldown (s)" },
            _cooldownInput,
            new Label { Left = 170, Top = 220, Text = "Interval (ms)" },
            _intervalInput,
            new Label { Left = 320, Top = 220, Text = "Chat thr." },
            _chatThresholdInput,
            _backgroundCaptureCheck,
            new Label { Left = 230, Top = 255, Text = "Cửa sổ game" },
            _windowTitleCombo,
            _refreshWindowsButton,
            _relativeRegionCheck,
            _adbCaptureCheck,
            new Label { Left = 20, Top = 346, Text = "ADB path (vd: adb hoặc C:\\Android\\platform-tools\\adb.exe)" },
            _adbPathInput,
            new Label { Left = 310, Top = 352, Text = "Device serial (optional)" },
            _adbSerialInput,
            new Label { Left = 20, Top = 400, Text = "Lặp âm thanh" },
            _soundRepeatInput,
            new Label { Left = 180, Top = 400, Text = "Volume (%)" },
            _soundVolumeInput,
            _soundTestButton
        ]);

        _chatRegionButton.Click += (_, _) => SelectChatRegion();
        _captureTemplateButton.Click += (_, _) => CaptureTemplates();
        _openTemplateFolderButton.Click += (_, _) => OpenTemplateFolder();
        _refreshWindowsButton.Click += (_, _) => RefreshWindowList();
        _soundTestButton.Click += (_, _) => TestSound();
        _startButton.Click += (_, _) => StartScan();
        _stopButton.Click += (_, _) => StopScan();

        FormClosing += (_, _) => SaveAndDispose();
        RefreshLabels();
    }

    private void SelectChatRegion()
    {
        Hide();
        using var picker = new RegionSelectorForm();
        if (picker.ShowDialog() == DialogResult.OK)
        {
            _settings.ChatRegion = picker.SelectedRegion;
            _settings.ChatRegionRelative = BuildRelativeRegion(_settings.ChatRegion);
        }
        Show();
        RefreshLabels();
    }

    private void CaptureTemplates()
    {
        TryDispose(_chatTemplate);
        _chatTemplate = null;

        if (HasRegion(_settings.ChatRegion))
        {
            if (ScreenCapture.TryCapture(
                    _settings.ChatRegion,
                    _settings.ChatRegionRelative,
                    _relativeRegionCheck.Checked && HasRelativeRegion(_settings.ChatRegionRelative),
                    _backgroundCaptureCheck.Checked,
                    CurrentWindowTitle(),
                    _adbCaptureCheck.Checked,
                    _adbPathInput.Text.Trim(),
                    _adbSerialInput.Text.Trim(),
                    out var bmp))
            {
                _chatTemplate = bmp;
            }
        }

        _statusLabel.Text = _chatTemplate is null
            ? "Không chụp được template. Kiểm tra vùng chat hoặc cửa sổ game."
            : "Đã chụp template. Hãy chụp lúc có kho báu để nhận diện tốt hơn.";

        try
        {
            TemplateStorage.Save(_chatTemplate);
        }
        catch
        {
            _statusLabel.Text = "Đã chụp template nhưng lưu file thất bại.";
        }
    }

    private void StartScan()
    {
        if (_chatTemplate is null)
        {
            MessageBox.Show("Bạn cần chụp template trước.", "Thiếu template", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _settings.CooldownSeconds = (int)_cooldownInput.Value;
        _settings.ScanIntervalMs = (int)_intervalInput.Value;
        _settings.ChatThreshold = (double)_chatThresholdInput.Value;
        _settings.UseBackgroundWindowCapture = _backgroundCaptureCheck.Checked;
        _settings.GameWindowTitle = CurrentWindowTitle();
        _settings.UseRelativeRegions = _relativeRegionCheck.Checked;
        _settings.UseAdbCapture = _adbCaptureCheck.Checked;
        _settings.AdbPath = _adbPathInput.Text.Trim();
        _settings.AdbDeviceSerial = _adbSerialInput.Text.Trim();
        _settings.AlertSoundRepeatCount = (int)_soundRepeatInput.Value;
        _settings.AlertSoundVolumePercent = (int)_soundVolumeInput.Value;
        _settings.Save();

        _scanTimer.Interval = _settings.ScanIntervalMs;
        _scanTimer.Start();
        _startButton.Enabled = false;
        _stopButton.Enabled = true;
        _statusLabel.Text = "Đang quét...";
    }

    private void StopScan()
    {
        _scanTimer.Stop();
        _startButton.Enabled = true;
        _stopButton.Enabled = false;
        _statusLabel.Text = "Đã dừng.";
    }

    private void ScanTimerOnTick(object? sender, EventArgs e)
    {
        if ((DateTime.Now - _lastAlertAt).TotalSeconds < _settings.CooldownSeconds)
        {
            return;
        }

        double chatScore = 0;
        var chatMatched = false;

        if (_chatTemplate is not null && HasRegion(_settings.ChatRegion))
        {
            if (ScreenCapture.TryCapture(
                    _settings.ChatRegion,
                    _settings.ChatRegionRelative,
                    _relativeRegionCheck.Checked && HasRelativeRegion(_settings.ChatRegionRelative),
                    _backgroundCaptureCheck.Checked,
                    CurrentWindowTitle(),
                    _adbCaptureCheck.Checked,
                    _adbPathInput.Text.Trim(),
                    _adbSerialInput.Text.Trim(),
                    out var currentChat))
            {
                using (currentChat)
                {
                    chatScore = TemplateMatcher.Similarity(_chatTemplate, currentChat!);
                    chatMatched = chatScore >= _settings.ChatThreshold;
                }
            }
        }

        _statusLabel.Text = $"Đang quét... chat={chatScore:F3}";

        if (!chatMatched)
        {
            return;
        }

        _lastAlertAt = DateTime.Now;
        NotificationService.Alert(
            this,
            _notifyIcon,
            "Phát hiện dấu hiệu kho báu trong Last Z.",
            (int)_soundRepeatInput.Value,
            (int)_soundVolumeInput.Value);
        _statusLabel.Text = $"ALERT! chat={chatScore:F3}";
    }

    private void SaveAndDispose()
    {
        _settings.CooldownSeconds = (int)_cooldownInput.Value;
        _settings.ScanIntervalMs = (int)_intervalInput.Value;
        _settings.ChatThreshold = (double)_chatThresholdInput.Value;
        _settings.UseBackgroundWindowCapture = _backgroundCaptureCheck.Checked;
        _settings.GameWindowTitle = CurrentWindowTitle();
        _settings.UseRelativeRegions = _relativeRegionCheck.Checked;
        _settings.UseAdbCapture = _adbCaptureCheck.Checked;
        _settings.AdbPath = _adbPathInput.Text.Trim();
        _settings.AdbDeviceSerial = _adbSerialInput.Text.Trim();
        _settings.AlertSoundRepeatCount = (int)_soundRepeatInput.Value;
        _settings.AlertSoundVolumePercent = (int)_soundVolumeInput.Value;
        _settings.Save();

        _scanTimer.Stop();
        _scanTimer.Dispose();
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        TryDispose(_chatTemplate);
    }

    private void RefreshLabels()
    {
        _chatRegionLabel.Text = $"Chat region: {RegionText(_settings.ChatRegion)}";
        _statusLabel.Text = "Chọn vùng chat, chụp template, rồi bắt đầu quét.";
    }

    private static bool HasRegion(Rectangle rect) => rect.Width > 5 && rect.Height > 5;
    private static bool HasRelativeRegion(RectangleF rect) => rect.Width > 0.001f && rect.Height > 0.001f;

    private static string RegionText(Rectangle r) =>
        HasRegion(r) ? $"{r.X}, {r.Y}, {r.Width}, {r.Height}" : "(chưa chọn)";

    private RectangleF BuildRelativeRegion(Rectangle selectedRegion)
    {
        if (!_relativeRegionCheck.Checked)
        {
            return RectangleF.Empty;
        }

        if (!WindowCapture.TryGetWindowBounds(CurrentWindowTitle(), out var windowBounds))
        {
            _statusLabel.Text = "Khong lay duoc cua so game de tinh vung tuong doi.";
            return RectangleF.Empty;
        }

        var x = (selectedRegion.X - windowBounds.X) / (float)windowBounds.Width;
        var y = (selectedRegion.Y - windowBounds.Y) / (float)windowBounds.Height;
        var w = selectedRegion.Width / (float)windowBounds.Width;
        var h = selectedRegion.Height / (float)windowBounds.Height;

        if (x < 0 || y < 0 || x + w > 1 || y + h > 1)
        {
            _statusLabel.Text = "Vung chon nam ngoai cua so game. Thu chon lai.";
            return RectangleF.Empty;
        }

        return new RectangleF(x, y, w, h);
    }

    private void OpenTemplateFolder()
    {
        try
        {
            Directory.CreateDirectory(TemplateStorage.TemplatesFolderPath);
            Process.Start(new ProcessStartInfo
            {
                FileName = TemplateStorage.TemplatesFolderPath,
                UseShellExecute = true
            });
        }
        catch
        {
            _statusLabel.Text = "Khong mo duoc thu muc template.";
        }
    }

    private string CurrentWindowTitle()
    {
        return _windowTitleCombo.SelectedItem?.ToString()?.Trim() ?? string.Empty;
    }

    private void RefreshWindowList()
    {
        var previous = CurrentWindowTitle();
        LoadWindowTitles();
        SelectWindowTitle(previous);
    }

    private void LoadWindowTitles()
    {
        var titles = WindowCapture.ListVisibleWindowTitles();
        _windowTitleCombo.Items.Clear();
        foreach (var title in titles)
        {
            _windowTitleCombo.Items.Add(title);
        }
    }

    private void SelectWindowTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            if (_windowTitleCombo.Items.Count > 0)
            {
                _windowTitleCombo.SelectedIndex = 0;
            }
            return;
        }

        for (var i = 0; i < _windowTitleCombo.Items.Count; i++)
        {
            var item = _windowTitleCombo.Items[i]?.ToString();
            if (string.Equals(item, title, StringComparison.OrdinalIgnoreCase))
            {
                _windowTitleCombo.SelectedIndex = i;
                return;
            }
        }

        if (_windowTitleCombo.Items.Count > 0)
        {
            _windowTitleCombo.SelectedIndex = 0;
        }
    }

    private void TestSound()
    {
        NotificationService.Alert(
            this,
            _notifyIcon,
            "Test âm thanh alert",
            (int)_soundRepeatInput.Value,
            (int)_soundVolumeInput.Value);
    }

    private void LoadTemplatesFromDisk()
    {
        if (TemplateStorage.TryLoadChat(out var chatTemplate))
        {
            _chatTemplate = chatTemplate;
            _statusLabel.Text = "Da nap template da luu truoc do.";
        }
    }

    private static void TryDispose(IDisposable? disposable)
    {
        if (disposable is not null)
        {
            disposable.Dispose();
        }
    }
}
