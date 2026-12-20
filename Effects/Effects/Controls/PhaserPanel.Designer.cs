namespace Effects.Controls
{
    partial class PhaserPanel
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
            lblLow = new Label();
            trkLow = new TrackBar();
            numLow = new NumericUpDown();
            lblLowUnit = new Label();
            lblHigh = new Label();
            trkHigh = new TrackBar();
            numHigh = new NumericUpDown();
            lblHighUnit = new Label();
            lblFeedback = new Label();
            trkFeedback = new TrackBar();
            numFeedback = new NumericUpDown();
            lblFeedbackUnit = new Label();
            lblMix = new Label();
            trkMix = new TrackBar();
            numMix = new NumericUpDown();
            lblMixUnit = new Label();
            lblStereo = new Label();
            trkStereo = new TrackBar();
            numStereo = new NumericUpDown();
            lblStereoUnit = new Label();
            pltResponse = new ResponsePlot();
            lblStages = new Label();
            cboStages = new ComboBox();
            lblShape = new Label();
            cboShape = new ComboBox();
            lblPresets = new Label();
            btnClassic = new Button();
            btnResonant = new Button();
            lblMono = new Label();
            ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkDepth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDepth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkLow).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLow).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkHigh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHigh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkFeedback).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFeedback).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkMix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkStereo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStereo).BeginInit();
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
            trkRate.Location = new Point(125, 58);
            trkRate.Maximum = 1000;
            trkRate.Name = "trkRate";
            trkRate.Size = new Size(240, 46);
            trkRate.SmallChange = 10;
            trkRate.TabIndex = 2;
            trkRate.TickFrequency = 100;
            //
            // numRate
            //
            numRate.DecimalPlaces = 2;
            numRate.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numRate.Location = new Point(370, 62);
            numRate.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numRate.Minimum = new decimal(new int[] { 2, 0, 0, 131072 });
            numRate.Name = "numRate";
            numRate.Size = new Size(95, 31);
            numRate.TabIndex = 3;
            numRate.TextAlign = HorizontalAlignment.Right;
            numRate.Value = new decimal(new int[] { 50, 0, 0, 131072 });
            //
            // lblRateUnit
            //
            lblRateUnit.AutoSize = true;
            lblRateUnit.Location = new Point(468, 66);
            lblRateUnit.Name = "lblRateUnit";
            lblRateUnit.Size = new Size(40, 25);
            lblRateUnit.TabIndex = 4;
            lblRateUnit.Text = "Hz";
            //
            // lblDepth
            //
            lblDepth.AutoSize = true;
            lblDepth.Location = new Point(20, 114);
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
            trkDepth.Location = new Point(125, 106);
            trkDepth.Maximum = 100;
            trkDepth.Name = "trkDepth";
            trkDepth.Size = new Size(240, 46);
            trkDepth.SmallChange = 1;
            trkDepth.TabIndex = 6;
            trkDepth.TickFrequency = 10;
            //
            // numDepth
            //
            numDepth.DecimalPlaces = 0;
            numDepth.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numDepth.Location = new Point(370, 110);
            numDepth.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numDepth.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numDepth.Name = "numDepth";
            numDepth.Size = new Size(95, 31);
            numDepth.TabIndex = 7;
            numDepth.TextAlign = HorizontalAlignment.Right;
            numDepth.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // lblDepthUnit
            //
            lblDepthUnit.AutoSize = true;
            lblDepthUnit.Location = new Point(468, 114);
            lblDepthUnit.Name = "lblDepthUnit";
            lblDepthUnit.Size = new Size(40, 25);
            lblDepthUnit.TabIndex = 8;
            lblDepthUnit.Text = "%";
            //
            // lblLow
            //
            lblLow.AutoSize = true;
            lblLow.Location = new Point(20, 162);
            lblLow.Name = "lblLow";
            lblLow.Size = new Size(90, 25);
            lblLow.TabIndex = 9;
            lblLow.Text = "Sweep from";
            //
            // trkLow
            //
            trkLow.AutoSize = false;
            trkLow.BackColor = SystemColors.Window;
            trkLow.LargeChange = 50;
            trkLow.Location = new Point(125, 154);
            trkLow.Maximum = 1000;
            trkLow.Name = "trkLow";
            trkLow.Size = new Size(240, 46);
            trkLow.SmallChange = 10;
            trkLow.TabIndex = 10;
            trkLow.TickFrequency = 100;
            //
            // numLow
            //
            numLow.DecimalPlaces = 0;
            numLow.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            numLow.Location = new Point(370, 158);
            numLow.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numLow.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            numLow.Name = "numLow";
            numLow.Size = new Size(95, 31);
            numLow.TabIndex = 11;
            numLow.TextAlign = HorizontalAlignment.Right;
            numLow.Value = new decimal(new int[] { 200, 0, 0, 0 });
            //
            // lblLowUnit
            //
            lblLowUnit.AutoSize = true;
            lblLowUnit.Location = new Point(468, 162);
            lblLowUnit.Name = "lblLowUnit";
            lblLowUnit.Size = new Size(40, 25);
            lblLowUnit.TabIndex = 12;
            lblLowUnit.Text = "Hz";
            //
            // lblHigh
            //
            lblHigh.AutoSize = true;
            lblHigh.Location = new Point(20, 210);
            lblHigh.Name = "lblHigh";
            lblHigh.Size = new Size(90, 25);
            lblHigh.TabIndex = 13;
            lblHigh.Text = "Sweep to";
            //
            // trkHigh
            //
            trkHigh.AutoSize = false;
            trkHigh.BackColor = SystemColors.Window;
            trkHigh.LargeChange = 50;
            trkHigh.Location = new Point(125, 202);
            trkHigh.Maximum = 1000;
            trkHigh.Name = "trkHigh";
            trkHigh.Size = new Size(240, 46);
            trkHigh.SmallChange = 10;
            trkHigh.TabIndex = 14;
            trkHigh.TickFrequency = 100;
            //
            // numHigh
            //
            numHigh.DecimalPlaces = 0;
            numHigh.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            numHigh.Location = new Point(370, 206);
            numHigh.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numHigh.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            numHigh.Name = "numHigh";
            numHigh.Size = new Size(95, 31);
            numHigh.TabIndex = 15;
            numHigh.TextAlign = HorizontalAlignment.Right;
            numHigh.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            //
            // lblHighUnit
            //
            lblHighUnit.AutoSize = true;
            lblHighUnit.Location = new Point(468, 210);
            lblHighUnit.Name = "lblHighUnit";
            lblHighUnit.Size = new Size(40, 25);
            lblHighUnit.TabIndex = 16;
            lblHighUnit.Text = "Hz";
            //
            // lblFeedback
            //
            lblFeedback.AutoSize = true;
            lblFeedback.Location = new Point(20, 258);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(90, 25);
            lblFeedback.TabIndex = 17;
            lblFeedback.Text = "Feedback";
            //
            // trkFeedback
            //
            trkFeedback.AutoSize = false;
            trkFeedback.BackColor = SystemColors.Window;
            trkFeedback.LargeChange = 9;
            trkFeedback.Location = new Point(125, 250);
            trkFeedback.Maximum = 190;
            trkFeedback.Name = "trkFeedback";
            trkFeedback.Size = new Size(240, 46);
            trkFeedback.SmallChange = 1;
            trkFeedback.TabIndex = 18;
            trkFeedback.TickFrequency = 19;
            //
            // numFeedback
            //
            numFeedback.DecimalPlaces = 0;
            numFeedback.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numFeedback.Location = new Point(370, 254);
            numFeedback.Maximum = new decimal(new int[] { 95, 0, 0, 0 });
            numFeedback.Minimum = new decimal(new int[] { 95, 0, 0, -2147483648 });
            numFeedback.Name = "numFeedback";
            numFeedback.Size = new Size(95, 31);
            numFeedback.TabIndex = 19;
            numFeedback.TextAlign = HorizontalAlignment.Right;
            numFeedback.Value = new decimal(new int[] { 20, 0, 0, 0 });
            //
            // lblFeedbackUnit
            //
            lblFeedbackUnit.AutoSize = true;
            lblFeedbackUnit.Location = new Point(468, 258);
            lblFeedbackUnit.Name = "lblFeedbackUnit";
            lblFeedbackUnit.Size = new Size(40, 25);
            lblFeedbackUnit.TabIndex = 20;
            lblFeedbackUnit.Text = "%";
            //
            // lblMix
            //
            lblMix.AutoSize = true;
            lblMix.Location = new Point(20, 306);
            lblMix.Name = "lblMix";
            lblMix.Size = new Size(90, 25);
            lblMix.TabIndex = 21;
            lblMix.Text = "Mix";
            //
            // trkMix
            //
            trkMix.AutoSize = false;
            trkMix.BackColor = SystemColors.Window;
            trkMix.LargeChange = 5;
            trkMix.Location = new Point(125, 298);
            trkMix.Maximum = 100;
            trkMix.Name = "trkMix";
            trkMix.Size = new Size(240, 46);
            trkMix.SmallChange = 1;
            trkMix.TabIndex = 22;
            trkMix.TickFrequency = 10;
            //
            // numMix
            //
            numMix.DecimalPlaces = 0;
            numMix.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numMix.Location = new Point(370, 302);
            numMix.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numMix.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numMix.Name = "numMix";
            numMix.Size = new Size(95, 31);
            numMix.TabIndex = 23;
            numMix.TextAlign = HorizontalAlignment.Right;
            numMix.Value = new decimal(new int[] { 50, 0, 0, 0 });
            //
            // lblMixUnit
            //
            lblMixUnit.AutoSize = true;
            lblMixUnit.Location = new Point(468, 306);
            lblMixUnit.Name = "lblMixUnit";
            lblMixUnit.Size = new Size(40, 25);
            lblMixUnit.TabIndex = 24;
            lblMixUnit.Text = "%";
            //
            // lblStereo
            //
            lblStereo.AutoSize = true;
            lblStereo.Location = new Point(20, 354);
            lblStereo.Name = "lblStereo";
            lblStereo.Size = new Size(90, 25);
            lblStereo.TabIndex = 25;
            lblStereo.Text = "Stereo";
            //
            // trkStereo
            //
            trkStereo.AutoSize = false;
            trkStereo.BackColor = SystemColors.Window;
            trkStereo.LargeChange = 9;
            trkStereo.Location = new Point(125, 346);
            trkStereo.Maximum = 180;
            trkStereo.Name = "trkStereo";
            trkStereo.Size = new Size(240, 46);
            trkStereo.SmallChange = 1;
            trkStereo.TabIndex = 26;
            trkStereo.TickFrequency = 18;
            //
            // numStereo
            //
            numStereo.DecimalPlaces = 0;
            numStereo.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            numStereo.Location = new Point(370, 350);
            numStereo.Maximum = new decimal(new int[] { 180, 0, 0, 0 });
            numStereo.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numStereo.Name = "numStereo";
            numStereo.Size = new Size(95, 31);
            numStereo.TabIndex = 27;
            numStereo.TextAlign = HorizontalAlignment.Right;
            numStereo.Value = new decimal(new int[] { 0, 0, 0, 0 });
            //
            // lblStereoUnit
            //
            lblStereoUnit.AutoSize = true;
            lblStereoUnit.Location = new Point(468, 354);
            lblStereoUnit.Name = "lblStereoUnit";
            lblStereoUnit.Size = new Size(40, 25);
            lblStereoUnit.TabIndex = 28;
            lblStereoUnit.Text = "deg";
            //
            // pltResponse
            //
            pltResponse.Location = new Point(530, 62);
            pltResponse.Name = "pltResponse";
            pltResponse.Size = new Size(342, 190);
            pltResponse.TabIndex = 29;
            //
            // lblStages
            //
            lblStages.AutoSize = true;
            lblStages.Location = new Point(530, 270);
            lblStages.Name = "lblStages";
            lblStages.Size = new Size(60, 25);
            lblStages.TabIndex = 30;
            lblStages.Text = "Stages";
            //
            // cboStages
            //
            cboStages.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStages.FormattingEnabled = true;
            cboStages.Items.AddRange(new object[] { "2 (1 notch)", "4 (2 notches)", "6 (3 notches)", "8 (4 notches)", "10 (5 notches)", "12 (6 notches)" });
            cboStages.Location = new Point(652, 266);
            cboStages.Name = "cboStages";
            cboStages.SelectedIndexChanged += cboStages_SelectedIndexChanged;
            cboStages.Size = new Size(220, 33);
            cboStages.TabIndex = 31;
            //
            // lblShape
            //
            lblShape.AutoSize = true;
            lblShape.Location = new Point(530, 314);
            lblShape.Name = "lblShape";
            lblShape.Size = new Size(93, 25);
            lblShape.TabIndex = 32;
            lblShape.Text = "Waveform";
            //
            // cboShape
            //
            cboShape.DropDownStyle = ComboBoxStyle.DropDownList;
            cboShape.FormattingEnabled = true;
            cboShape.Items.AddRange(new object[] { "Sine", "Triangle" });
            cboShape.Location = new Point(652, 310);
            cboShape.Name = "cboShape";
            cboShape.SelectedIndexChanged += cboShape_SelectedIndexChanged;
            cboShape.Size = new Size(220, 33);
            cboShape.TabIndex = 33;
            //
            // lblPresets
            //
            lblPresets.AutoSize = true;
            lblPresets.Location = new Point(530, 360);
            lblPresets.Name = "lblPresets";
            lblPresets.Size = new Size(68, 25);
            lblPresets.TabIndex = 34;
            lblPresets.Text = "Presets";
            //
            // btnClassic
            //
            btnClassic.Click += btnClassic_Click;
            btnClassic.Location = new Point(652, 353);
            btnClassic.Name = "btnClassic";
            btnClassic.Size = new Size(106, 39);
            btnClassic.TabIndex = 35;
            btnClassic.Text = "Classic";
            btnClassic.UseVisualStyleBackColor = true;
            //
            // btnResonant
            //
            btnResonant.Click += btnResonant_Click;
            btnResonant.Location = new Point(766, 353);
            btnResonant.Name = "btnResonant";
            btnResonant.Size = new Size(106, 39);
            btnResonant.TabIndex = 36;
            btnResonant.Text = "Resonant";
            btnResonant.UseVisualStyleBackColor = true;
            //
            // lblMono
            //
            lblMono.AutoSize = true;
            lblMono.ForeColor = Color.Firebrick;
            lblMono.Location = new Point(150, 19);
            lblMono.Name = "lblMono";
            lblMono.Size = new Size(560, 25);
            lblMono.TabIndex = 37;
            lblMono.Text = "The chosen output is mono. Stereo sweep needs a stereo output.";
            lblMono.Visible = false;
            //
            // PhaserPanel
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
            Controls.Add(lblLow);
            Controls.Add(trkLow);
            Controls.Add(numLow);
            Controls.Add(lblLowUnit);
            Controls.Add(lblHigh);
            Controls.Add(trkHigh);
            Controls.Add(numHigh);
            Controls.Add(lblHighUnit);
            Controls.Add(lblFeedback);
            Controls.Add(trkFeedback);
            Controls.Add(numFeedback);
            Controls.Add(lblFeedbackUnit);
            Controls.Add(lblMix);
            Controls.Add(trkMix);
            Controls.Add(numMix);
            Controls.Add(lblMixUnit);
            Controls.Add(lblStereo);
            Controls.Add(trkStereo);
            Controls.Add(numStereo);
            Controls.Add(lblStereoUnit);
            Controls.Add(pltResponse);
            Controls.Add(lblStages);
            Controls.Add(cboStages);
            Controls.Add(lblShape);
            Controls.Add(cboShape);
            Controls.Add(lblPresets);
            Controls.Add(btnClassic);
            Controls.Add(btnResonant);
            Controls.Add(lblMono);
            Name = "PhaserPanel";
            Size = new Size(892, 408);
            ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkDepth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDepth).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkLow).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLow).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkHigh).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHigh).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkFeedback).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFeedback).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkMix).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMix).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkStereo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStereo).EndInit();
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
        private Label lblLow;
        private TrackBar trkLow;
        private NumericUpDown numLow;
        private Label lblLowUnit;
        private Label lblHigh;
        private TrackBar trkHigh;
        private NumericUpDown numHigh;
        private Label lblHighUnit;
        private Label lblFeedback;
        private TrackBar trkFeedback;
        private NumericUpDown numFeedback;
        private Label lblFeedbackUnit;
        private Label lblMix;
        private TrackBar trkMix;
        private NumericUpDown numMix;
        private Label lblMixUnit;
        private Label lblStereo;
        private TrackBar trkStereo;
        private NumericUpDown numStereo;
        private Label lblStereoUnit;
        private ResponsePlot pltResponse;
        private Label lblStages;
        private ComboBox cboStages;
        private Label lblShape;
        private ComboBox cboShape;
        private Label lblPresets;
        private Button btnClassic;
        private Button btnResonant;
        private Label lblMono;
    }
}
