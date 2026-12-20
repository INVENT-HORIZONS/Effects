namespace Effects.Controls
{
    partial class ChorusPanel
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
            lblRate = new Label();
            trkRate = new TrackBar();
            numRate = new NumericUpDown();
            lblRateUnit = new Label();
            lblDepth = new Label();
            trkDepth = new TrackBar();
            numDepth = new NumericUpDown();
            lblDepthUnit = new Label();
            lblDelay = new Label();
            trkDelay = new TrackBar();
            numDelay = new NumericUpDown();
            lblDelayUnit = new Label();
            lblWidth = new Label();
            trkWidth = new TrackBar();
            numWidth = new NumericUpDown();
            lblWidthUnit = new Label();
            lblMix = new Label();
            trkMix = new TrackBar();
            numMix = new NumericUpDown();
            lblMixUnit = new Label();
            lblFeedback = new Label();
            trkFeedback = new TrackBar();
            numFeedback = new NumericUpDown();
            lblFeedbackUnit = new Label();
            lblVoices = new Label();
            numVoices = new NumericUpDown();
            lblShape = new Label();
            cboShape = new ComboBox();
            lblMono = new Label();
            ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkDepth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDepth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkMix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkFeedback).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFeedback).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numVoices).BeginInit();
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
            // lblRate
            //
            lblRate.AutoSize = true;
            lblRate.Location = new Point(20, 66);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(90, 25);
            lblRate.TabIndex = 1;
            lblRate.Text = "Rate";
            //
            // trkRate
            //
            trkRate.AutoSize = false;
            trkRate.BackColor = SystemColors.Window;
            trkRate.LargeChange = 50;
            trkRate.Location = new Point(120, 58);
            trkRate.Maximum = 1000;
            trkRate.Name = "trkRate";
            trkRate.Size = new Size(560, 48);
            trkRate.SmallChange = 10;
            trkRate.TabIndex = 2;
            trkRate.TickFrequency = 100;
            //
            // numRate
            //
            numRate.DecimalPlaces = 2;
            numRate.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numRate.Location = new Point(700, 62);
            numRate.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numRate.Minimum = new decimal(new int[] { 5, 0, 0, 131072 });
            numRate.Name = "numRate";
            numRate.Size = new Size(110, 31);
            numRate.TabIndex = 3;
            numRate.TextAlign = HorizontalAlignment.Right;
            numRate.Value = new decimal(new int[] { 80, 0, 0, 131072 });
            //
            // lblRateUnit
            //
            lblRateUnit.AutoSize = true;
            lblRateUnit.Location = new Point(818, 66);
            lblRateUnit.Name = "lblRateUnit";
            lblRateUnit.Size = new Size(36, 25);
            lblRateUnit.TabIndex = 4;
            lblRateUnit.Text = "Hz";
            //
            // lblDepth
            //
            lblDepth.AutoSize = true;
            lblDepth.Location = new Point(20, 116);
            lblDepth.Name = "lblDepth";
            lblDepth.Size = new Size(90, 25);
            lblDepth.TabIndex = 5;
            lblDepth.Text = "Depth";
            //
            // trkDepth
            //
            trkDepth.AutoSize = false;
            trkDepth.BackColor = SystemColors.Window;
            trkDepth.LargeChange = 5;
            trkDepth.Location = new Point(120, 108);
            trkDepth.Maximum = 100;
            trkDepth.Name = "trkDepth";
            trkDepth.Size = new Size(560, 48);
            trkDepth.SmallChange = 1;
            trkDepth.TabIndex = 6;
            trkDepth.TickFrequency = 10;
            //
            // numDepth
            //
            numDepth.DecimalPlaces = 1;
            numDepth.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numDepth.Location = new Point(700, 112);
            numDepth.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDepth.Minimum = new decimal(new int[] { 0, 0, 0, 65536 });
            numDepth.Name = "numDepth";
            numDepth.Size = new Size(110, 31);
            numDepth.TabIndex = 7;
            numDepth.TextAlign = HorizontalAlignment.Right;
            numDepth.Value = new decimal(new int[] { 30, 0, 0, 65536 });
            //
            // lblDepthUnit
            //
            lblDepthUnit.AutoSize = true;
            lblDepthUnit.Location = new Point(818, 116);
            lblDepthUnit.Name = "lblDepthUnit";
            lblDepthUnit.Size = new Size(36, 25);
            lblDepthUnit.TabIndex = 8;
            lblDepthUnit.Text = "ms";
            //
            // lblDelay
            //
            lblDelay.AutoSize = true;
            lblDelay.Location = new Point(20, 166);
            lblDelay.Name = "lblDelay";
            lblDelay.Size = new Size(90, 25);
            lblDelay.TabIndex = 9;
            lblDelay.Text = "Delay";
            //
            // trkDelay
            //
            trkDelay.AutoSize = false;
            trkDelay.BackColor = SystemColors.Window;
            trkDelay.LargeChange = 17;
            trkDelay.Location = new Point(120, 158);
            trkDelay.Maximum = 350;
            trkDelay.Name = "trkDelay";
            trkDelay.Size = new Size(560, 48);
            trkDelay.SmallChange = 3;
            trkDelay.TabIndex = 10;
            trkDelay.TickFrequency = 35;
            //
            // numDelay
            //
            numDelay.DecimalPlaces = 1;
            numDelay.Increment = new decimal(new int[] { 10, 0, 0, 65536 });
            numDelay.Location = new Point(700, 162);
            numDelay.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            numDelay.Minimum = new decimal(new int[] { 50, 0, 0, 65536 });
            numDelay.Name = "numDelay";
            numDelay.Size = new Size(110, 31);
            numDelay.TabIndex = 11;
            numDelay.TextAlign = HorizontalAlignment.Right;
            numDelay.Value = new decimal(new int[] { 200, 0, 0, 65536 });
            //
            // lblDelayUnit
            //
            lblDelayUnit.AutoSize = true;
            lblDelayUnit.Location = new Point(818, 166);
            lblDelayUnit.Name = "lblDelayUnit";
            lblDelayUnit.Size = new Size(36, 25);
            lblDelayUnit.TabIndex = 12;
            lblDelayUnit.Text = "ms";
            //
            // lblWidth
            //
            lblWidth.AutoSize = true;
            lblWidth.Location = new Point(20, 216);
            lblWidth.Name = "lblWidth";
            lblWidth.Size = new Size(90, 25);
            lblWidth.TabIndex = 13;
            lblWidth.Text = "Width";
            //
            // trkWidth
            //
            trkWidth.AutoSize = false;
            trkWidth.BackColor = SystemColors.Window;
            trkWidth.LargeChange = 5;
            trkWidth.Location = new Point(120, 208);
            trkWidth.Maximum = 100;
            trkWidth.Name = "trkWidth";
            trkWidth.Size = new Size(560, 48);
            trkWidth.SmallChange = 1;
            trkWidth.TabIndex = 14;
            trkWidth.TickFrequency = 10;
            //
            // numWidth
            //
            numWidth.DecimalPlaces = 0;
            numWidth.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numWidth.Location = new Point(700, 212);
            numWidth.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numWidth.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numWidth.Name = "numWidth";
            numWidth.Size = new Size(110, 31);
            numWidth.TabIndex = 15;
            numWidth.TextAlign = HorizontalAlignment.Right;
            numWidth.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // lblWidthUnit
            //
            lblWidthUnit.AutoSize = true;
            lblWidthUnit.Location = new Point(818, 216);
            lblWidthUnit.Name = "lblWidthUnit";
            lblWidthUnit.Size = new Size(36, 25);
            lblWidthUnit.TabIndex = 16;
            lblWidthUnit.Text = "%";
            //
            // lblMix
            //
            lblMix.AutoSize = true;
            lblMix.Location = new Point(20, 266);
            lblMix.Name = "lblMix";
            lblMix.Size = new Size(90, 25);
            lblMix.TabIndex = 17;
            lblMix.Text = "Mix";
            //
            // trkMix
            //
            trkMix.AutoSize = false;
            trkMix.BackColor = SystemColors.Window;
            trkMix.LargeChange = 5;
            trkMix.Location = new Point(120, 258);
            trkMix.Maximum = 100;
            trkMix.Name = "trkMix";
            trkMix.Size = new Size(560, 48);
            trkMix.SmallChange = 1;
            trkMix.TabIndex = 18;
            trkMix.TickFrequency = 10;
            //
            // numMix
            //
            numMix.DecimalPlaces = 0;
            numMix.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numMix.Location = new Point(700, 262);
            numMix.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numMix.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numMix.Name = "numMix";
            numMix.Size = new Size(110, 31);
            numMix.TabIndex = 19;
            numMix.TextAlign = HorizontalAlignment.Right;
            numMix.Value = new decimal(new int[] { 50, 0, 0, 0 });
            //
            // lblMixUnit
            //
            lblMixUnit.AutoSize = true;
            lblMixUnit.Location = new Point(818, 266);
            lblMixUnit.Name = "lblMixUnit";
            lblMixUnit.Size = new Size(36, 25);
            lblMixUnit.TabIndex = 20;
            lblMixUnit.Text = "%";
            //
            // lblFeedback
            //
            lblFeedback.AutoSize = true;
            lblFeedback.Location = new Point(20, 316);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(90, 25);
            lblFeedback.TabIndex = 21;
            lblFeedback.Text = "Feedback";
            //
            // trkFeedback
            //
            trkFeedback.AutoSize = false;
            trkFeedback.BackColor = SystemColors.Window;
            trkFeedback.LargeChange = 5;
            trkFeedback.Location = new Point(120, 308);
            trkFeedback.Maximum = 50;
            trkFeedback.Name = "trkFeedback";
            trkFeedback.Size = new Size(560, 48);
            trkFeedback.SmallChange = 1;
            trkFeedback.TabIndex = 22;
            trkFeedback.TickFrequency = 5;
            //
            // numFeedback
            //
            numFeedback.DecimalPlaces = 0;
            numFeedback.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numFeedback.Location = new Point(700, 312);
            numFeedback.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numFeedback.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numFeedback.Name = "numFeedback";
            numFeedback.Size = new Size(110, 31);
            numFeedback.TabIndex = 23;
            numFeedback.TextAlign = HorizontalAlignment.Right;
            numFeedback.Value = new decimal(new int[] { 0, 0, 0, 0 });
            //
            // lblFeedbackUnit
            //
            lblFeedbackUnit.AutoSize = true;
            lblFeedbackUnit.Location = new Point(818, 316);
            lblFeedbackUnit.Name = "lblFeedbackUnit";
            lblFeedbackUnit.Size = new Size(36, 25);
            lblFeedbackUnit.TabIndex = 24;
            lblFeedbackUnit.Text = "%";
            //
            // lblVoices
            //
            lblVoices.AutoSize = true;
            lblVoices.Location = new Point(20, 368);
            lblVoices.Name = "lblVoices";
            lblVoices.Size = new Size(60, 25);
            lblVoices.TabIndex = 25;
            lblVoices.Text = "Voices";
            //
            // numVoices
            //
            numVoices.Location = new Point(132, 364);
            numVoices.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            numVoices.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numVoices.Name = "numVoices";
            numVoices.Size = new Size(80, 31);
            numVoices.TabIndex = 26;
            numVoices.TextAlign = HorizontalAlignment.Right;
            numVoices.Value = new decimal(new int[] { 2, 0, 0, 0 });
            numVoices.ValueChanged += numVoices_ValueChanged;
            //
            // lblShape
            //
            lblShape.AutoSize = true;
            lblShape.Location = new Point(260, 368);
            lblShape.Name = "lblShape";
            lblShape.Size = new Size(93, 25);
            lblShape.TabIndex = 27;
            lblShape.Text = "Waveform";
            //
            // cboShape
            //
            cboShape.DropDownStyle = ComboBoxStyle.DropDownList;
            cboShape.FormattingEnabled = true;
            cboShape.Items.AddRange(new object[] { "Sine", "Triangle" });
            cboShape.Location = new Point(365, 364);
            cboShape.Name = "cboShape";
            cboShape.SelectedIndexChanged += cboShape_SelectedIndexChanged;
            cboShape.Size = new Size(180, 33);
            cboShape.TabIndex = 28;
            //
            // lblMono
            //
            lblMono.AutoSize = true;
            lblMono.ForeColor = Color.Firebrick;
            lblMono.Location = new Point(150, 19);
            lblMono.Name = "lblMono";
            lblMono.Size = new Size(560, 25);
            lblMono.TabIndex = 29;
            lblMono.Text = "The chosen output is mono. Width needs a stereo output.";
            lblMono.Visible = false;
            //
            // ChorusPanel
            //
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(chkEnabled);
            Controls.Add(lblRate);
            Controls.Add(trkRate);
            Controls.Add(numRate);
            Controls.Add(lblRateUnit);
            Controls.Add(lblDepth);
            Controls.Add(trkDepth);
            Controls.Add(numDepth);
            Controls.Add(lblDepthUnit);
            Controls.Add(lblDelay);
            Controls.Add(trkDelay);
            Controls.Add(numDelay);
            Controls.Add(lblDelayUnit);
            Controls.Add(lblWidth);
            Controls.Add(trkWidth);
            Controls.Add(numWidth);
            Controls.Add(lblWidthUnit);
            Controls.Add(lblMix);
            Controls.Add(trkMix);
            Controls.Add(numMix);
            Controls.Add(lblMixUnit);
            Controls.Add(lblFeedback);
            Controls.Add(trkFeedback);
            Controls.Add(numFeedback);
            Controls.Add(lblFeedbackUnit);
            Controls.Add(lblVoices);
            Controls.Add(numVoices);
            Controls.Add(lblShape);
            Controls.Add(cboShape);
            Controls.Add(lblMono);
            Name = "ChorusPanel";
            Size = new Size(892, 408);
            ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkDepth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDepth).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkMix).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMix).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkFeedback).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFeedback).EndInit();
            ((System.ComponentModel.ISupportInitialize)numVoices).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkEnabled;
        private Label lblRate;
        private TrackBar trkRate;
        private NumericUpDown numRate;
        private Label lblRateUnit;
        private Label lblDepth;
        private TrackBar trkDepth;
        private NumericUpDown numDepth;
        private Label lblDepthUnit;
        private Label lblDelay;
        private TrackBar trkDelay;
        private NumericUpDown numDelay;
        private Label lblDelayUnit;
        private Label lblWidth;
        private TrackBar trkWidth;
        private NumericUpDown numWidth;
        private Label lblWidthUnit;
        private Label lblMix;
        private TrackBar trkMix;
        private NumericUpDown numMix;
        private Label lblMixUnit;
        private Label lblFeedback;
        private TrackBar trkFeedback;
        private NumericUpDown numFeedback;
        private Label lblFeedbackUnit;
        private Label lblVoices;
        private NumericUpDown numVoices;
        private Label lblShape;
        private ComboBox cboShape;
        private Label lblMono;
    }
}
