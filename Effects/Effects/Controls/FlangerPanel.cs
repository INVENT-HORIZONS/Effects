// The controls on the Flanger tab, with a graph of what the effect is doing to each frequency. They write straight to the
// FlangerEffect, which smooths every change itself.
using System.ComponentModel;
using Effects.Audio;

namespace Effects.Controls
{
    public partial class FlangerPanel : UserControl
    {
        private const double PlotSampleRate = 48000;    // the curves are almost the same at any other rate
        private const double PlotMaxHz = 5000;

        private bool playing;

        public FlangerPanel()
        {
            InitializeComponent();
            pltResponse.UseLinearScale(PlotMaxHz);      // the notches are evenly spaced in Hz
            Connect(trkRate, numRate, true, value => Effect.RateHz = value);
            Connect(trkDepth, numDepth, false, value => Effect.Depth = value / 100f);
            Connect(trkDelay, numDelay, true, value => Effect.DelayMs = value);
            Connect(trkMix, numMix, false, value => Effect.Mix = value / 100f);
            Connect(trkFeedback, numFeedback, false, value => Effect.Feedback = value / 100f);
            Connect(trkStereo, numStereo, false, value => Effect.StereoDegrees = value);
            cboShape.SelectedIndex = 0;
        }

        /// <summary>Raised when the Enabled box is ticked or cleared.</summary>
        public event EventHandler? EffectEnabledChanged;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FlangerEffect Effect { get; } = new();

        /// <summary>Shows or hides the warning that the chosen output has only one channel.</summary>
        public void SetOutputIsMono(bool isMono)
        {
            lblMono.Visible = isMono;
        }

        /// <summary>Call regularly while playing so that the graph follows the sweep, and once with false on stopping.</summary>
        public void UpdatePlot(bool playing)
        {
            this.playing = playing;
            if (!Visible)
            {
                return;     // another tab is showing
            }
            // The middle of the sweep stands in while there is nothing to follow
            bool moving = playing && Effect.DelayMsLeft > 0;
            double left = moving ? Effect.DelayMsLeft : Effect.DelayMs, right = moving ? Effect.DelayMsRight : left;
            double direct = Effect.ThroughZero ? Effect.DelayMs : 0, mix = Effect.Mix, feedback = Effect.Feedback;
            bool vintage = Effect.Vintage;
            Func<double, double> Curve(double delay) => hz => FlangerEffect.ResponseDb(hz, delay, direct, mix, feedback, vintage, PlotSampleRate);
            pltResponse.SetCurves(Curve(left), moving && Effect.StereoDegrees > 0 ? Curve(right) : null);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            UpdatePlot(playing);
        }

        private void Connect(TrackBar slider, NumericUpDown number, bool logarithmic, Action<float> change)
        {
            _ = new SliderPair(slider, number, logarithmic, value =>
            {
                change(value);
                UpdatePlot(playing);
            });
        }

        private void chkEnabled_CheckedChanged(object sender, EventArgs e)
        {
            Effect.Enabled = chkEnabled.Checked;
            EffectEnabledChanged?.Invoke(this, EventArgs.Empty);
        }

        private void chkThroughZero_CheckedChanged(object sender, EventArgs e)
        {
            Effect.ThroughZero = chkThroughZero.Checked;
            UpdatePlot(playing);
        }

        private void chkVintage_CheckedChanged(object sender, EventArgs e)
        {
            Effect.Vintage = chkVintage.Checked;
            UpdatePlot(playing);
        }

        private void cboShape_SelectedIndexChanged(object sender, EventArgs e)
        {
            Effect.Shape = (FlangerShape)cboShape.SelectedIndex;    // the list is in the same order as the enum
        }

        private void btnClassic_Click(object sender, EventArgs e) =>
            UsePreset(rate: 0.2m, depth: 80, delay: 2m, mix: 100, feedback: 50, throughZero: false);

        private void btnMetallic_Click(object sender, EventArgs e) =>
            UsePreset(rate: 0.1m, depth: 60, delay: 1.5m, mix: 100, feedback: 85, throughZero: false);

        private void btnThroughZero_Click(object sender, EventArgs e) =>
            UsePreset(rate: 0.1m, depth: 60, delay: 3m, mix: -100, feedback: 0, throughZero: true);

        /// <summary>The stereo and vintage settings are left as they are.</summary>
        private void UsePreset(decimal rate, int depth, decimal delay, int mix, int feedback, bool throughZero)
        {
            numRate.Value = rate;
            numDepth.Value = depth;
            numDelay.Value = delay;
            numMix.Value = mix;
            numFeedback.Value = feedback;
            chkThroughZero.Checked = throughZero;
            cboShape.SelectedIndex = 0;
        }
    }
}
