// Main window: start/stop, volume and meters at the top, with one tab of controls per effect below.
// Tabs only choose which controls are showing. Every effect that is enabled stays in the sound, whichever tab is open.
// The devices are chosen in Audio > Configure Input/Output (DeviceDialog).
using Effects.Audio;
using NAudio.Wave;

namespace Effects
{
    public partial class frmEffects : Form
    {
        private readonly IAudioEffect[] chain;
        private readonly string settingsPath;
        private AudioSettings settings;
        private AudioDeviceInfo? input, output;     // the devices that Start will use, or null if there are none
        private LivePassthrough? live;
        private double shownDelayMs;

        public frmEffects() : this(AudioSettings.DefaultPath)
        {
        }

        public frmEffects(string settingsPath)
        {
            InitializeComponent();
            this.settingsPath = settingsPath;
            settings = AudioSettings.Load(settingsPath);

            // The fixed processing order.
            // Autopan makes its input mono, so it comes first: later, it would undo the width of the others.
            // Stereo width comes last, because mixing its two sides together afterwards sounds hollow, and both
            // autopan and echo do that to their input.
            chain = [autopanPanel.Effect, chorusPanel.Effect, phaserPanel.Effect, flangerPanel.Effect, echoPanel.Effect, reverbPanel.Effect, widthPanel.Effect];
            ShowVolume();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            FindDevices();
            AudioDevices.DevicesChanged += AudioDevices_DevicesChanged;
            AudioDevices.StartWatching();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            AudioDevices.DevicesChanged -= AudioDevices_DevicesChanged;
            AudioDevices.StopWatching();
            live?.Dispose();
            live = null;
            base.OnFormClosed(e);
        }

        private void AudioDevices_DevicesChanged(object? sender, EventArgs e) => RunOnUi(() =>
        {
            if (live == null)       // while running, keep the devices in use; they are looked up again on Stop
            {
                FindDevices();
            }
        });

        // ---- Devices ----

        /// <summary>
        /// Finds the saved devices. One that is not connected is replaced by the Windows default for now, but stays
        /// saved, so it is used again once it is plugged back in.
        /// </summary>
        private void FindDevices()
        {
            AudioDeviceInfo? oldInput = input, oldOutput = output;
            try
            {
                input = FindDevice(DeviceKind.Input, settings.InputId);
                output = FindDevice(DeviceKind.Output, settings.OutputId);
            }
            catch (Exception ex)
            {
                input = output = null;
                lblStatus.Text = "Could not list the audio devices: " + ex.Message;
            }
            if ((oldInput != null && oldInput.Id != input?.Id) || (oldOutput != null && oldOutput.Id != output?.Id))
            {
                trkVolume.Value = 0;    // a level that suited one pair of devices could howl or blast on another
            }
            ShowDevices();
        }

        private static AudioDeviceInfo? FindDevice(DeviceKind kind, string? savedId)
        {
            List<AudioDeviceInfo> devices = AudioDevices.GetDevices(kind);
            string? defaultId = AudioDevices.GetDefault(kind)?.Id;
            return devices.Find(d => d.Id == savedId) ?? devices.Find(d => d.Id == defaultId) ?? devices.FirstOrDefault();
        }

        private void ShowDevices()
        {
            lblInputDevice.Text = Describe(input);
            lblOutputDevice.Text = Describe(output);
            lblMode.Text = $"{settings.BufferMs} ms buffer, {(settings.Exclusive ? "exclusive" : "shared")} mode";
            bool inputMissing = IsFallback(input, settings.InputId), outputMissing = IsFallback(output, settings.OutputId);
            lblFallback.Text = $"Your saved {(inputMissing && outputMissing ? "devices are" : inputMissing ? "input is" : "output is")} not connected, so the Windows default is being used.";
            lblFallback.Visible = inputMissing || outputMissing;
            autopanPanel.SetOutputIsMono(output?.Channels == 1);
            chorusPanel.SetOutputIsMono(output?.Channels == 1);
            widthPanel.SetOutputIsMono(output?.Channels == 1);
            phaserPanel.SetOutputIsMono(output?.Channels == 1);
            flangerPanel.SetOutputIsMono(output?.Channels == 1);
            echoPanel.SetOutputIsMono(output?.Channels == 1);
            reverbPanel.SetOutputIsMono(output?.Channels == 1);
            btnStart.Text = live != null ? "Stop" : "Start";
            btnStart.Enabled = live != null || (input != null && output != null);
        }

        private static bool IsFallback(AudioDeviceInfo? device, string? savedId) => device != null && savedId != null && savedId != device.Id;

        private static string Describe(AudioDeviceInfo? device)
        {
            if (device == null)
            {
                return "None found";
            }
            string format = device.SampleRate == 0 ? "" : $"  ({device.SampleRate:N0} Hz, {AudioDevices.DescribeChannels(device.Channels).ToLower()})";
            return device.Name + format;
        }

        private void mnuConfigure_Click(object sender, EventArgs e)
        {
            using var dialog = new DeviceDialog(settings);
            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Settings == settings)
            {
                return;
            }
            settings = dialog.Settings;
            bool wasRunning = live != null;
            StopAudio("Stopped");       // also looks the devices up again
            try
            {
                settings.Save(settingsPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, "The new settings are in use, but could not be saved for next time.\n\n" + ex.Message,
                                "Settings not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            if (wasRunning)
            {
                StartAudio();
            }
        }

        private void mnuExit_Click(object sender, EventArgs e) => Close();

        // ---- Start and stop ----

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (live != null)
            {
                StopAudio("Stopped");
            }
            else
            {
                StartAudio();
            }
        }

        private void StartAudio()
        {
            if (input == null || output == null)
            {
                return;
            }
            Cursor = Cursors.WaitCursor;
            string? error = null;
            try
            {
                live = new LivePassthrough(input.Id, output.Id, settings.BufferMs, settings.Exclusive, chain);
                live.Stopped += Live_Stopped;
                live.Queue.Gain = VolumeGain;
                live.Start();
                shownDelayMs = 0;
                tmrMeters.Start();
                ShowDevices();
            }
            catch (Exception ex)
            {
                error = ex.Message;
                StopAudio("Could not start");
            }
            Cursor = Cursors.Default;
            if (error != null)
            {
                string hint = settings.Exclusive
                    ? "Another program may be using one of these devices, or it may not allow exclusive mode. Try turning exclusive mode off in Audio > Configure Input/Output."
                    : "Check that both devices are connected and not in use by another program.";
                MessageBox.Show(this, error + "\n\n" + hint, "Could not start the audio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void StopAudio(string status)
        {
            tmrMeters.Stop();
            live?.Dispose();
            live = null;
            mtrInput.Reset();
            mtrOutput.Reset();
            flangerPanel.UpdatePlot(playing: false);
            phaserPanel.UpdatePlot(playing: false);
            lblStatus.Text = status;
            FindDevices();
        }

        private void Live_Stopped(object? sender, StoppedEventArgs e) => RunOnUi(() =>
        {
            if (live != null && sender == live)     // not one that has already been stopped or replaced
            {
                StopAudio("Stopped: a device was disconnected or stopped responding" + (e.Exception == null ? "" : $" ({e.Exception.Message})"));
            }
        });

        /// <summary>Runs something on the window's thread. Safe to call from an audio thread while the window is closing.</summary>
        private void RunOnUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }
            try
            {
                BeginInvoke(action);
            }
            catch (InvalidOperationException)
            {
                // The window closed in between
            }
        }

        // ---- Volume, meters and tabs ----

        private void autopanPanel_EffectEnabledChanged(object sender, EventArgs e)
        {
            tabAutopan.Text = autopanPanel.Effect.Enabled ? "Autopan (on)" : "Autopan";
        }

        private void chorusPanel_EffectEnabledChanged(object sender, EventArgs e)
        {
            tabChorus.Text = chorusPanel.Effect.Enabled ? "Chorus (on)" : "Chorus";
        }

        private void widthPanel_EffectEnabledChanged(object sender, EventArgs e)
        {
            tabWidth.Text = widthPanel.Effect.Enabled ? "Stereo Width (on)" : "Stereo Width";
        }

        private void phaserPanel_EffectEnabledChanged(object sender, EventArgs e)
        {
            tabPhaser.Text = phaserPanel.Effect.Enabled ? "Phaser (on)" : "Phaser";
        }

        private void flangerPanel_EffectEnabledChanged(object sender, EventArgs e)
        {
            tabFlanger.Text = flangerPanel.Effect.Enabled ? "Flanger (on)" : "Flanger";
        }

        private void echoPanel_EffectEnabledChanged(object sender, EventArgs e)
        {
            tabEcho.Text = echoPanel.Effect.Enabled ? "Echo (on)" : "Echo";
        }

        private void reverbPanel_EffectEnabledChanged(object sender, EventArgs e)
        {
            tabReverb.Text = reverbPanel.Effect.Enabled ? "Reverb (on)" : "Reverb";
        }

        private void trkVolume_ValueChanged(object sender, EventArgs e)
        {
            ShowVolume();
            if (live != null)
            {
                live.Queue.Gain = VolumeGain;
            }
        }

        /// <summary>Squared, because hearing is not linear: this spreads the useful range along the slider.</summary>
        private float VolumeGain => trkVolume.Value * trkVolume.Value / 10000f;

        private void ShowVolume()
        {
            lblVolumeValue.Text = trkVolume.Value == 0 ? "Silent" : $"{trkVolume.Value} %";
        }

        private void tmrMeters_Tick(object sender, EventArgs e)
        {
            if (live == null)
            {
                return;
            }
            LiveQueue queue = live.Queue;
            mtrInput.SetPeaks(queue.TakeInputPeak(0), queue.TakeInputPeak(1));
            mtrOutput.SetPeaks(queue.TakeOutputPeak(0), queue.TakeOutputPeak(1));
            widthPanel.ShowMonoCheck();
            flangerPanel.UpdatePlot(playing: true);
            phaserPanel.UpdatePlot(playing: true);
            double delay = live.EstimatedDelayMs;
            shownDelayMs = shownDelayMs == 0 ? delay : shownDelayMs + (delay - shownDelayMs) * 0.05;    // steady enough to read
            lblStatus.Text = $"Running at {queue.WaveFormat.SampleRate:N0} Hz     Estimated delay: {shownDelayMs:0} ms plus hardware     Dropouts: {queue.Underruns + queue.Overruns}";
        }
    }
}
