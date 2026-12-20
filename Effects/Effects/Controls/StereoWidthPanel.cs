// The controls on the Stereo Width tab. They write straight to the StereoWidthEffect, which smooths every change itself.
using System.ComponentModel;
using Effects.Audio;

namespace Effects.Controls
{
    public partial class StereoWidthPanel : UserControl
    {
        private const float SlightLossDb = -1.5f, StrongLossDb = -4.5f;

        public StereoWidthPanel()
        {
            InitializeComponent();
            _ = new SliderPair(trkDelay, numDelay, false, value => Effect.DelayMs = value);
            _ = new SliderPair(trkLevel, numLevel, false, value => Effect.Level = value / 100f);
            cboSide.SelectedIndex = 1;
            ShowMonoCheck();
        }

        /// <summary>Raised when the Enabled box is ticked or cleared.</summary>
        public event EventHandler? EffectEnabledChanged;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public StereoWidthEffect Effect { get; } = new();

        /// <summary>Shows or hides the warning that the chosen output has only one channel.</summary>
        public void SetOutputIsMono(bool isMono)
        {
            lblMono.Visible = isMono;
        }

        /// <summary>Call regularly while playing, to update the mono check.</summary>
        public void ShowMonoCheck()
        {
            float db = Effect.MonoChangeDb;
            if (db == StereoWidthEffect.SilentDb)
            {
                lblMonoCheck.Text = "Shown while the effect is on and you are playing";
                return;
            }
            string meaning = db > SlightLossDb ? "little is lost" : db > StrongLossDb ? "will sound thinner" : "strong cancelling";
            lblMonoCheck.Text = $"{Math.Min(db, 0f):0.0} dB if mixed to mono: {meaning}";
        }

        private void chkEnabled_CheckedChanged(object sender, EventArgs e)
        {
            Effect.Enabled = chkEnabled.Checked;
            EffectEnabledChanged?.Invoke(this, EventArgs.Empty);
        }

        private void cboSide_SelectedIndexChanged(object sender, EventArgs e)
        {
            Effect.DelayLeft = cboSide.SelectedIndex == 0;
        }
    }
}
