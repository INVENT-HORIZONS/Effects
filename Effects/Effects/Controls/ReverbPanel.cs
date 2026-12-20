// The controls on the Reverb tab. They write straight to the ReverbEffect, which smooths every change itself.
using System.ComponentModel;
using Effects.Audio;

namespace Effects.Controls
{
    public partial class ReverbPanel : UserControl
    {
        public ReverbPanel()
        {
            InitializeComponent();
            _ = new SliderPair(trkPreDelay, numPreDelay, false, value => Effect.PreDelayMs = value);
            _ = new SliderPair(trkDecay, numDecay, true, value => Effect.DecaySeconds = value);
            _ = new SliderPair(trkSize, numSize, false, value => Effect.Size = value / 100f);
            _ = new SliderPair(trkDamping, numDamping, false, value => Effect.Damping = value / 100f);
            _ = new SliderPair(trkDiffusion, numDiffusion, false, value => Effect.Diffusion = value / 100f);
            _ = new SliderPair(trkEarly, numEarly, false, value => Effect.Early = value / 100f);
            _ = new SliderPair(trkLowCut, numLowCut, true, value => Effect.LowCutHz = value);
            _ = new SliderPair(trkHighCut, numHighCut, true, value => Effect.HighCutHz = value);
            _ = new SliderPair(trkModulation, numModulation, false, value => Effect.Modulation = value / 100f);
            _ = new SliderPair(trkWidth, numWidth, false, value => Effect.Width = value / 100f);
            _ = new SliderPair(trkMix, numMix, false, value => Effect.Mix = value / 100f);
        }

        /// <summary>Raised when the Enabled box is ticked or cleared.</summary>
        public event EventHandler? EffectEnabledChanged;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ReverbEffect Effect { get; } = new();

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

        private void chkFreeze_CheckedChanged(object sender, EventArgs e)
        {
            Effect.Freeze = chkFreeze.Checked;
        }

        private void btnRoom_Click(object sender, EventArgs e) =>
            UsePreset(preDelay: 5, decay: 0.5m, size: 20, damping: 50, diffusion: 80, early: 60, lowCut: 100, highCut: 8000, modulation: 10, width: 80, mix: 30);

        private void btnHall_Click(object sender, EventArgs e) =>
            UsePreset(preDelay: 25, decay: 2.2m, size: 65, damping: 45, diffusion: 75, early: 35, lowCut: 80, highCut: 9000, modulation: 20, width: 100, mix: 35);

        private void btnPlate_Click(object sender, EventArgs e) =>
            UsePreset(preDelay: 0, decay: 1.8m, size: 35, damping: 15, diffusion: 100, early: 0, lowCut: 150, highCut: 14000, modulation: 25, width: 100, mix: 35);

        private void btnCathedral_Click(object sender, EventArgs e) =>
            UsePreset(preDelay: 45, decay: 6m, size: 100, damping: 55, diffusion: 85, early: 25, lowCut: 60, highCut: 7000, modulation: 30, width: 100, mix: 45);

        private void UsePreset(int preDelay, decimal decay, int size, int damping, int diffusion, int early, int lowCut, int highCut, int modulation, int width, int mix)
        {
            chkFreeze.Checked = false;      // otherwise nothing new would be heard
            numPreDelay.Value = preDelay;
            numDecay.Value = decay;
            numSize.Value = size;
            numDamping.Value = damping;
            numDiffusion.Value = diffusion;
            numEarly.Value = early;
            numLowCut.Value = lowCut;
            numHighCut.Value = highCut;
            numModulation.Value = modulation;
            numWidth.Value = width;
            numMix.Value = mix;
        }
    }
}
