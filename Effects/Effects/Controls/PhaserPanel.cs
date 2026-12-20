// The controls on the Phaser tab, with a graph of what the effect is doing to each frequency. They write straight to the
// PhaserEffect, which smooths every change itself.
using System.ComponentModel;
using Effects.Audio;

namespace Effects.Controls
{
    public partial class PhaserPanel : UserControl
    {
        private const double PlotSampleRate = 48000;    // the curves are almost the same at any other rate

        private bool playing;

        public PhaserPanel()
        {
            InitializeComponent();
            Connect(trkRate, numRate, true, value => Effect.RateHz = value);
            Connect(trkDepth, numDepth, false, value => Effect.Depth = value / 100f);
            Connect(trkLow, numLow, true, value => Effect.LowHz = value);
            Connect(trkHigh, numHigh, true, value => Effect.HighHz = value);
            Connect(trkFeedback, numFeedback, false, value => Effect.Feedback = value / 100f);
            Connect(trkMix, numMix, false, value => Effect.Mix = value / 100f);
            Connect(trkStereo, numStereo, false, value => Effect.StereoDegrees = value);
            cboStages.SelectedIndex = 1;
            cboShape.SelectedIndex = 0;
        }

        /// <summary>Raised when the Enabled box is ticked or cleared.</summary>
        public event EventHandler? EffectEnabledChanged;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PhaserEffect Effect { get; } = new();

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
            bool moving = playing && Effect.BreakHzLeft > 0;
            double leftHz = moving ? Effect.BreakHzLeft : Effect.CentreHz, rightHz = moving ? Effect.BreakHzRight : leftHz;
            int stages = Effect.Stages;
            double feedback = Effect.Feedback, mix = Effect.Mix;
            Func<double, double> Curve(double breakHz) => hz => PhaserEffect.ResponseDb(hz, breakHz, stages, feedback, mix, PlotSampleRate);
            pltResponse.SetCurves(Curve(leftHz), moving && Effect.StereoDegrees > 0 ? Curve(rightHz) : null);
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

        private void cboStages_SelectedIndexChanged(object sender, EventArgs e)
        {
            Effect.Stages = 2 * (cboStages.SelectedIndex + 1);      // the list is 2, 4, 6, 8, 10, 12
            UpdatePlot(playing);
        }

        private void cboShape_SelectedIndexChanged(object sender, EventArgs e)
        {
            Effect.Shape = (PhaserShape)cboShape.SelectedIndex;     // the list is in the same order as the enum
        }

        private void btnClassic_Click(object sender, EventArgs e) => UsePreset(rate: 0.5m, low: 200, high: 2000, feedback: 20);

        private void btnResonant_Click(object sender, EventArgs e) => UsePreset(rate: 0.3m, low: 150, high: 3000, feedback: 75);

        /// <summary>Both presets have four stages. The stereo setting is left as it is.</summary>
        private void UsePreset(decimal rate, int low, int high, int feedback)
        {
            numRate.Value = rate;
            numDepth.Value = 100;
            numLow.Value = low;
            numHigh.Value = high;
            numFeedback.Value = feedback;
            numMix.Value = 50;
            cboStages.SelectedIndex = 1;
            cboShape.SelectedIndex = 0;
        }
    }
}
