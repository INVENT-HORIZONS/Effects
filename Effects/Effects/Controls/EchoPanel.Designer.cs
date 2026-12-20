namespace Effects.Controls
{
    partial class EchoPanel
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            chkEnabled = new CheckBox();
            lblDelay = new Label();
            trkDelay = new TrackBar();
            numDelay = new NumericUpDown();
            lblDelayUnit = new Label();
            lblFeedback = new Label();
            trkFeedback = new TrackBar();
            numFeedback = new NumericUpDown();
            lblFeedbackUnit = new Label();
            lblMix = new Label();
            trkMix = new TrackBar();
            numMix = new NumericUpDown();
            lblMixUnit = new Label();
            lblTone = new Label();
            trkTone = new TrackBar();
            numTone = new NumericUpDown();
            lblToneUnit = new Label();
            lblStereo = new Label();
            cboStereo = new ComboBox();
            btnTap = new Button();
            lblTap = new Label();
            lblMono = new Label();
            ((System.ComponentModel.ISupportInitialize)trkDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkFeedback).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFeedback).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkMix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkTone).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTone).BeginInit();
            SuspendLayout();
            //
            // chkEnabled
            //
            chkEnabled.AutoSize = true;
            chkEnabled.CheckedChanged += chkEnabled_CheckedChanged;
            chkEnabled.Location = new Point(20, 18);
            chkEnabled.Name = "chkEnabled";
            chkEnabled.Size = new Size(101, 29);
            chkEnabled.TabIndex = 0;
            chkEnabled.Text = "Enabled";
            chkEnabled.UseVisualStyleBackColor = true;
            //
            // lblDelay
            //
            lblDelay.AutoSize = true;
            lblDelay.Location = new Point(20, 68);
            lblDelay.Name = "lblDelay";
            lblDelay.Size = new Size(90, 25);
            lblDelay.TabIndex = 1;
            lblDelay.Text = "Delay";
            //
            // trkDelay
            //
            trkDelay.AutoSize = false;
            trkDelay.BackColor = SystemColors.Window;
            trkDelay.LargeChange = 99;
            trkDelay.Location = new Point(120, 60);
            trkDelay.Maximum = 1999;
            trkDelay.Name = "trkDelay";
            trkDelay.Size = new Size(560, 52);
            trkDelay.SmallChange = 9;
            trkDelay.TabIndex = 2;
            trkDelay.TickFrequency = 199;
            //
            // numDelay
            //
            numDelay.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            numDelay.Location = new Point(700, 64);
            numDelay.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            numDelay.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDelay.Name = "numDelay";
            numDelay.Size = new Size(110, 31);
            numDelay.TabIndex = 3;
            numDelay.TextAlign = HorizontalAlignment.Right;
            numDelay.Value = new decimal(new int[] { 400, 0, 0, 0 });
            //
            // lblDelayUnit
            //
            lblDelayUnit.AutoSize = true;
            lblDelayUnit.Location = new Point(818, 68);
            lblDelayUnit.Name = "lblDelayUnit";
            lblDelayUnit.Size = new Size(36, 25);
            lblDelayUnit.TabIndex = 4;
            lblDelayUnit.Text = "ms";
            //
            // lblFeedback
            //
            lblFeedback.AutoSize = true;
            lblFeedback.Location = new Point(20, 126);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(90, 25);
            lblFeedback.TabIndex = 5;
            lblFeedback.Text = "Feedback";
            //
            // trkFeedback
            //
            trkFeedback.AutoSize = false;
            trkFeedback.BackColor = SystemColors.Window;
            trkFeedback.LargeChange = 5;
            trkFeedback.Location = new Point(120, 118);
            trkFeedback.Maximum = 95;
            trkFeedback.Name = "trkFeedback";
            trkFeedback.Size = new Size(560, 52);
            trkFeedback.SmallChange = 1;
            trkFeedback.TabIndex = 6;
            trkFeedback.TickFrequency = 9;
            //
            // numFeedback
            //
            numFeedback.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numFeedback.Location = new Point(700, 122);
            numFeedback.Maximum = new decimal(new int[] { 95, 0, 0, 0 });
            numFeedback.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numFeedback.Name = "numFeedback";
            numFeedback.Size = new Size(110, 31);
            numFeedback.TabIndex = 7;
            numFeedback.TextAlign = HorizontalAlignment.Right;
            numFeedback.Value = new decimal(new int[] { 40, 0, 0, 0 });
            //
            // lblFeedbackUnit
            //
            lblFeedbackUnit.AutoSize = true;
            lblFeedbackUnit.Location = new Point(818, 126);
            lblFeedbackUnit.Name = "lblFeedbackUnit";
            lblFeedbackUnit.Size = new Size(36, 25);
            lblFeedbackUnit.TabIndex = 8;
            lblFeedbackUnit.Text = "%";
            //
            // lblMix
            //
            lblMix.AutoSize = true;
            lblMix.Location = new Point(20, 184);
            lblMix.Name = "lblMix";
            lblMix.Size = new Size(90, 25);
            lblMix.TabIndex = 9;
            lblMix.Text = "Mix";
            //
            // trkMix
            //
            trkMix.AutoSize = false;
            trkMix.BackColor = SystemColors.Window;
            trkMix.LargeChange = 5;
            trkMix.Location = new Point(120, 176);
            trkMix.Maximum = 100;
            trkMix.Name = "trkMix";
            trkMix.Size = new Size(560, 52);
            trkMix.SmallChange = 1;
            trkMix.TabIndex = 10;
            trkMix.TickFrequency = 10;
            //
            // numMix
            //
            numMix.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numMix.Location = new Point(700, 180);
            numMix.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numMix.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numMix.Name = "numMix";
            numMix.Size = new Size(110, 31);
            numMix.TabIndex = 11;
            numMix.TextAlign = HorizontalAlignment.Right;
            numMix.Value = new decimal(new int[] { 30, 0, 0, 0 });
            //
            // lblMixUnit
            //
            lblMixUnit.AutoSize = true;
            lblMixUnit.Location = new Point(818, 184);
            lblMixUnit.Name = "lblMixUnit";
            lblMixUnit.Size = new Size(36, 25);
            lblMixUnit.TabIndex = 12;
            lblMixUnit.Text = "%";
            //
            // lblTone
            //
            lblTone.AutoSize = true;
            lblTone.Location = new Point(20, 242);
            lblTone.Name = "lblTone";
            lblTone.Size = new Size(90, 25);
            lblTone.TabIndex = 13;
            lblTone.Text = "Tone";
            //
            // trkTone
            //
            trkTone.AutoSize = false;
            trkTone.BackColor = SystemColors.Window;
            trkTone.LargeChange = 50;
            trkTone.Location = new Point(120, 234);
            trkTone.Maximum = 1000;
            trkTone.Name = "trkTone";
            trkTone.Size = new Size(560, 52);
            trkTone.SmallChange = 5;
            trkTone.TabIndex = 14;
            trkTone.TickFrequency = 100;
            //
            // numTone
            //
            numTone.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numTone.Location = new Point(700, 238);
            numTone.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            numTone.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            numTone.Name = "numTone";
            numTone.Size = new Size(110, 31);
            numTone.TabIndex = 15;
            numTone.TextAlign = HorizontalAlignment.Right;
            numTone.Value = new decimal(new int[] { 6000, 0, 0, 0 });
            //
            // lblToneUnit
            //
            lblToneUnit.AutoSize = true;
            lblToneUnit.Location = new Point(818, 242);
            lblToneUnit.Name = "lblToneUnit";
            lblToneUnit.Size = new Size(36, 25);
            lblToneUnit.TabIndex = 16;
            lblToneUnit.Text = "Hz";
            //
            // lblStereo
            //
            lblStereo.AutoSize = true;
            lblStereo.Location = new Point(20, 308);
            lblStereo.Name = "lblStereo";
            lblStereo.Size = new Size(76, 25);
            lblStereo.TabIndex = 17;
            lblStereo.Text = "Repeats";
            //
            // cboStereo
            //
            cboStereo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStereo.FormattingEnabled = true;
            cboStereo.Items.AddRange(new object[] { "Mono (centre)", "Ping-pong (left, right)" });
            cboStereo.Location = new Point(132, 304);
            cboStereo.Name = "cboStereo";
            cboStereo.SelectedIndexChanged += cboStereo_SelectedIndexChanged;
            cboStereo.Size = new Size(260, 33);
            cboStereo.TabIndex = 18;
            //
            // btnTap
            //
            btnTap.Click += btnTap_Click;
            btnTap.Location = new Point(430, 300);
            btnTap.Name = "btnTap";
            btnTap.Size = new Size(140, 41);
            btnTap.TabIndex = 19;
            btnTap.Text = "Tap tempo";
            btnTap.UseVisualStyleBackColor = true;
            //
            // lblTap
            //
            lblTap.AutoSize = true;
            lblTap.ForeColor = SystemColors.GrayText;
            lblTap.Location = new Point(580, 308);
            lblTap.Name = "lblTap";
            lblTap.Size = new Size(280, 25);
            lblTap.TabIndex = 20;
            lblTap.Text = "Click in time with the beat";
            //
            // lblMono
            //
            lblMono.AutoSize = true;
            lblMono.ForeColor = Color.Firebrick;
            lblMono.Location = new Point(150, 19);
            lblMono.Name = "lblMono";
            lblMono.Size = new Size(560, 25);
            lblMono.TabIndex = 21;
            lblMono.Text = "The chosen output is mono. Ping-pong needs a stereo output.";
            lblMono.Visible = false;
            //
            // EchoPanel
            //
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(chkEnabled);
            Controls.Add(lblDelay);
            Controls.Add(trkDelay);
            Controls.Add(numDelay);
            Controls.Add(lblDelayUnit);
            Controls.Add(lblFeedback);
            Controls.Add(trkFeedback);
            Controls.Add(numFeedback);
            Controls.Add(lblFeedbackUnit);
            Controls.Add(lblMix);
            Controls.Add(trkMix);
            Controls.Add(numMix);
            Controls.Add(lblMixUnit);
            Controls.Add(lblTone);
            Controls.Add(trkTone);
            Controls.Add(numTone);
            Controls.Add(lblToneUnit);
            Controls.Add(lblStereo);
            Controls.Add(cboStereo);
            Controls.Add(btnTap);
            Controls.Add(lblTap);
            Controls.Add(lblMono);
            Name = "EchoPanel";
            Size = new Size(892, 372);
            ((System.ComponentModel.ISupportInitialize)trkDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkFeedback).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFeedback).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkMix).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMix).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkTone).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTone).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkEnabled;
        private Label lblDelay;
        private TrackBar trkDelay;
        private NumericUpDown numDelay;
        private Label lblDelayUnit;
        private Label lblFeedback;
        private TrackBar trkFeedback;
        private NumericUpDown numFeedback;
        private Label lblFeedbackUnit;
        private Label lblMix;
        private TrackBar trkMix;
        private NumericUpDown numMix;
        private Label lblMixUnit;
        private Label lblTone;
        private TrackBar trkTone;
        private NumericUpDown numTone;
        private Label lblToneUnit;
        private Label lblStereo;
        private ComboBox cboStereo;
        private Button btnTap;
        private Label lblTap;
        private Label lblMono;
    }
}
