using System.Windows.Forms;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace LastZTreasureAlert;

public static class NotificationService
{
    public static void Alert(Form owner, NotifyIcon notifyIcon, string message, int repeatCount, int volumePercent)
    {
        _ = Task.Run(() =>
        {
            var repeats = Math.Max(1, repeatCount);
            var volume = Math.Clamp(volumePercent, 0, 100) / 100f;
            for (var i = 0; i < repeats; i++)
            {
                PlayTone(volume);
                Thread.Sleep(220);
            }
        });

        try
        {
            notifyIcon.BalloonTipTitle = "Last Z Treasure Alert";
            notifyIcon.BalloonTipText = message;
            notifyIcon.BalloonTipIcon = ToolTipIcon.Warning;
            notifyIcon.ShowBalloonTip(5000);
        }
        catch
        {
            // Ignore balloon failures and still show in-app popup.
        }

        void ShowPopup() => new AlertPopupForm(message).Show();

        if (owner.IsHandleCreated && owner.InvokeRequired)
        {
            owner.BeginInvoke((Action)ShowPopup);
            return;
        }

        ShowPopup();
    }

    /// <summary>Short sine beep (bip bip style).</summary>
    private static void PlayTone(float volume)
    {
        try
        {
            var signal = new SignalGenerator
            {
                Gain = Math.Clamp(volume, 0f, 1f),
                Frequency = 880,
                Type = SignalGeneratorType.Sin
            };

            using var output = new WaveOutEvent();
            var tone = new OffsetSampleProvider(signal) { Take = TimeSpan.FromMilliseconds(180) };
            output.Init(tone);
            output.Play();
            while (output.PlaybackState == PlaybackState.Playing)
            {
                Thread.Sleep(20);
            }
        }
        catch
        {
            System.Media.SystemSounds.Exclamation.Play();
        }
    }
}
