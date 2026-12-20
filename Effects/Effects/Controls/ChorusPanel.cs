// The controls on the Chorus tab. They write straight to the ChorusEffect, which smooths every change itself.
using System.ComponentModel;
using Effects.Audio;

namespace Effects.Controls
{
    public partial class ChorusPanel : UserControl
    {
        public ChorusPanel()
        {
            InitializeComponent();
            _ = new SliderPair(trkRate, numRate, true, value => Effect.RateHz = value);
            _ = new SliderPair(trkDepth, numDepth, false, value => Effect.DepthMs = value);
            _ = new SliderPair(trkDelay, numDelay, false, value => Effect.DelayMs = value);
            _ = new SliderPair(trkWidth, numWidth, false, value => Effect.Width = value / 100f);
            _ = new SliderPair(trkMix, numMix, false, value => Effect.Mix = value / 100f);
            _ = new SliderPair(trkFeedback, numFeedback, false, value => Effect.Feedback = value / 100f);
            Effect.Voices = (int)numVoices.Value;
            cboShape.SelectedIndex = 0;
        }

        /// <summary>Raised when the Enabled box is ticked or cleared.</summary>
        public event EventHandler? EffectEnabledChanged;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ChorusEffect Effect { get; } = new();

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

        private void numVoices_ValueChanged(object sender, EventArgs e)
        {
            Effect.Voices = (int)numVoices.Value;
        }

        private void cboShape_SelectedIndexChanged(object sender, EventArgs e)
        {
            Effect.Shape = (ChorusShape)cboShape.SelectedIndex;     // the list is in the same order as the enum
        }
    }
}
