// The controls on the Echo tab. They write straight to the EchoEffect, which smooths every change itself.
using System.ComponentModel;
using System.Diagnostics;
using Effects.Audio;

namespace Effects.Controls
{
    public partial class EchoPanel : UserControl
    {
        private const int MaxTaps = 5;      // the delay is the average gap between the last few taps

        private readonly List<long> taps = [];

        public EchoPanel()
        {
            InitializeComponent();
            _ = new SliderPair(trkDelay, numDelay, false, value => Effect.DelayMs = value);
            _ = new SliderPair(trkFeedback, numFeedback, false, value => Effect.Feedback = value / 100f);
            _ = new SliderPair(trkMix, numMix, false, value => Effect.Mix = value / 100f);
            _ = new SliderPair(trkTone, numTone, true, value => Effect.ToneHz = value);
            cboStereo.SelectedIndex = 0;
        }

        /// <summary>Raised when the Enabled box is ticked or cleared.</summary>
        public event EventHandler? EffectEnabledChanged;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public EchoEffect Effect { get; } = new();

        /// <summary>Shows or hides the warning that the chosen output has only one channel.</summary>
        public void SetOutputIsMono(bool isMono)
        {
            lblMono.Visible = isMono;
        }

        private void chkEnabled_CheckedChanged(object sender, EventArgs e)
        {
            Effect.Enabled = chkEnabled.Checked;
            EffectEnabledChanged?.Invoke(this, EventArgs.Empty);
        }

        private void cboStereo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Effect.PingPong = cboStereo.SelectedIndex == 1;
        }

        private void btnTap_Click(object sender, EventArgs e) => Tap(Stopwatch.GetTimestamp());

        /// <summary>Sets the delay from the time between taps. A gap longer than the longest delay starts a new count.</summary>
        internal void Tap(long timestamp)
        {
            if (taps.Count > 0 && Stopwatch.GetElapsedTime(taps[^1], timestamp).TotalMilliseconds > EchoEffect.MaxDelayMs)
            {
                taps.Clear();
            }
            taps.Add(timestamp);
            if (taps.Count > MaxTaps)
            {
                taps.RemoveAt(0);
            }
            if (taps.Count > 1)
            {
                double gap = Stopwatch.GetElapsedTime(taps[0], timestamp).TotalMilliseconds / (taps.Count - 1);
                numDelay.Value = Math.Clamp((decimal)Math.Round(gap), numDelay.Minimum, numDelay.Maximum);
            }
        }
    }
}
