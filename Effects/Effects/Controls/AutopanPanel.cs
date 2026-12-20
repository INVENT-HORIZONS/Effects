// The controls on the Autopan tab. They write straight to the AutopanEffect, which smooths every change itself.
using System.ComponentModel;
using Effects.Audio;

namespace Effects.Controls
{
    public partial class AutopanPanel : UserControl
    {
        private bool syncing;       // true while a slider and its number box are being matched up

        public AutopanPanel()
        {
            InitializeComponent();
            cboShape.SelectedIndex = 0;
            ShowRate(Effect.RateHz);
            trkRate.Value = RateToSlider(Effect.RateHz);
        }

        /// <summary>Raised when the Enabled box is ticked or cleared.</summary>
        public event EventHandler? EffectEnabledChanged;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AutopanEffect Effect { get; } = new();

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

        private void trkRate_ValueChanged(object sender, EventArgs e)
        {
            if (!syncing)
            {
                ShowRate(SliderToRate(trkRate.Value));
                Effect.RateHz = (float)numRate.Value;
            }
        }

        private void numRate_ValueChanged(object sender, EventArgs e)
        {
            if (!syncing)
            {
                Effect.RateHz = (float)numRate.Value;
                Sync(() => trkRate.Value = RateToSlider((double)numRate.Value));
            }
        }

        private void trkDepth_ValueChanged(object sender, EventArgs e)
        {
            if (!syncing)
            {
                Effect.Depth = trkDepth.Value / 100f;
                Sync(() => numDepth.Value = trkDepth.Value);
            }
        }

        private void numDepth_ValueChanged(object sender, EventArgs e)
        {
            if (!syncing)
            {
                Effect.Depth = (float)numDepth.Value / 100f;
                Sync(() => trkDepth.Value = (int)numDepth.Value);
            }
        }

        private void cboShape_SelectedIndexChanged(object sender, EventArgs e)
        {
            Effect.Shape = (PanShape)cboShape.SelectedIndex;    // the list is in the same order as the enum
        }

        private void ShowRate(double hz)
        {
            Sync(() => numRate.Value = Math.Clamp((decimal)Math.Round(hz, 2), numRate.Minimum, numRate.Maximum));
        }

        private void Sync(Action change)
        {
            syncing = true;
            change();
            syncing = false;
        }

        // The slider is logarithmic: each equal movement multiplies the rate by the same amount.
        private double SliderToRate(int position)
        {
            return AutopanEffect.MinRateHz * Math.Pow(AutopanEffect.MaxRateHz / AutopanEffect.MinRateHz, (double)position / trkRate.Maximum);
        }

        private int RateToSlider(double hz)
        {
            double position = Math.Log(hz / AutopanEffect.MinRateHz) / Math.Log(AutopanEffect.MaxRateHz / AutopanEffect.MinRateHz);
            return Math.Clamp((int)Math.Round(position * trkRate.Maximum), 0, trkRate.Maximum);
        }
    }
}
