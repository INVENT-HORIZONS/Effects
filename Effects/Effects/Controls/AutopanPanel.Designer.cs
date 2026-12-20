namespace Effects.Controls
{
    partial class AutopanPanel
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
            lblShape = new Label();
            cboShape = new ComboBox();
            lblMono = new Label();
            ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkDepth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDepth).BeginInit();
            SuspendLayout();
            //
            // chkEnabled
            //
            chkEnabled.AutoSize = true;
            chkEnabled.Location = new Point(20, 20);
            chkEnabled.Name = "chkEnabled";
            chkEnabled.Size = new Size(101, 29);
            chkEnabled.TabIndex = 0;
            chkEnabled.Text = "Enabled";
            chkEnabled.UseVisualStyleBackColor = true;
            chkEnabled.CheckedChanged += chkEnabled_CheckedChanged;
            //
            // lblRate
            //
            lblRate.AutoSize = true;
            lblRate.Location = new Point(20, 80);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(46, 25);
            lblRate.TabIndex = 1;
            lblRate.Text = "Rate";
            //
            // trkRate
            //
            trkRate.BackColor = SystemColors.Window;
            trkRate.Location = new Point(120, 72);
            trkRate.Maximum = 1000;
            trkRate.Name = "trkRate";
            trkRate.Size = new Size(560, 69);
            trkRate.SmallChange = 10;
            trkRate.LargeChange = 50;
            trkRate.TabIndex = 2;
            trkRate.TickFrequency = 100;
            trkRate.ValueChanged += trkRate_ValueChanged;
            //
            // numRate
            //
            numRate.DecimalPlaces = 2;
            numRate.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numRate.Location = new Point(700, 76);
            numRate.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numRate.Minimum = new decimal(new int[] { 5, 0, 0, 131072 });
            numRate.Name = "numRate";
            numRate.Size = new Size(110, 31);
            numRate.TabIndex = 3;
            numRate.TextAlign = HorizontalAlignment.Right;
            numRate.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numRate.ValueChanged += numRate_ValueChanged;
            //
            // lblRateUnit
            //
            lblRateUnit.AutoSize = true;
            lblRateUnit.Location = new Point(818, 80);
            lblRateUnit.Name = "lblRateUnit";
            lblRateUnit.Size = new Size(33, 25);
            lblRateUnit.TabIndex = 4;
            lblRateUnit.Text = "Hz";
            //
            // lblDepth
            //
            lblDepth.AutoSize = true;
            lblDepth.Location = new Point(20, 155);
            lblDepth.Name = "lblDepth";
            lblDepth.Size = new Size(60, 25);
            lblDepth.TabIndex = 5;
            lblDepth.Text = "Depth";
            //
            // trkDepth
            //
            trkDepth.BackColor = SystemColors.Window;
            trkDepth.Location = new Point(120, 147);
            trkDepth.Maximum = 100;
            trkDepth.Name = "trkDepth";
            trkDepth.Size = new Size(560, 69);
            trkDepth.LargeChange = 10;
            trkDepth.TabIndex = 6;
            trkDepth.TickFrequency = 10;
            trkDepth.Value = 100;
            trkDepth.ValueChanged += trkDepth_ValueChanged;
            //
            // numDepth
            //
            numDepth.Location = new Point(700, 151);
            numDepth.Name = "numDepth";
            numDepth.Size = new Size(110, 31);
            numDepth.TabIndex = 7;
            numDepth.TextAlign = HorizontalAlignment.Right;
            numDepth.Value = new decimal(new int[] { 100, 0, 0, 0 });
            numDepth.ValueChanged += numDepth_ValueChanged;
            //
            // lblDepthUnit
            //
            lblDepthUnit.AutoSize = true;
            lblDepthUnit.Location = new Point(818, 155);
            lblDepthUnit.Name = "lblDepthUnit";
            lblDepthUnit.Size = new Size(27, 25);
            lblDepthUnit.TabIndex = 8;
            lblDepthUnit.Text = "%";
            //
            // lblShape
            //
            lblShape.AutoSize = true;
            lblShape.Location = new Point(20, 230);
            lblShape.Name = "lblShape";
            lblShape.Size = new Size(93, 25);
            lblShape.TabIndex = 9;
            lblShape.Text = "Waveform";
            //
            // cboShape
            //
            cboShape.DropDownStyle = ComboBoxStyle.DropDownList;
            cboShape.FormattingEnabled = true;
            cboShape.Items.AddRange(new object[] { "Sine", "Triangle", "Square (smoothed)" });
            cboShape.Location = new Point(132, 226);
            cboShape.Name = "cboShape";
            cboShape.Size = new Size(240, 33);
            cboShape.TabIndex = 10;
            cboShape.SelectedIndexChanged += cboShape_SelectedIndexChanged;
            //
            // lblMono
            //
            lblMono.AutoSize = true;
            lblMono.ForeColor = Color.Firebrick;
            lblMono.Location = new Point(150, 21);
            lblMono.Name = "lblMono";
            lblMono.Size = new Size(560, 25);
            lblMono.TabIndex = 11;
            lblMono.Text = "The chosen output is mono. Autopan needs a stereo output to be heard.";
            lblMono.Visible = false;
            //
            // AutopanPanel
            //
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblMono);
            Controls.Add(cboShape);
            Controls.Add(lblShape);
            Controls.Add(lblDepthUnit);
            Controls.Add(numDepth);
            Controls.Add(trkDepth);
            Controls.Add(lblDepth);
            Controls.Add(lblRateUnit);
            Controls.Add(numRate);
            Controls.Add(trkRate);
            Controls.Add(lblRate);
            Controls.Add(chkEnabled);
            Name = "AutopanPanel";
            Size = new Size(880, 290);
            ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkDepth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDepth).EndInit();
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
        private Label lblShape;
        private ComboBox cboShape;
        private Label lblMono;
    }
}
