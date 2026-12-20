namespace Effects.Controls
{
    partial class StereoWidthPanel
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
            lblLevel = new Label();
            trkLevel = new TrackBar();
            numLevel = new NumericUpDown();
            lblLevelUnit = new Label();
            lblSide = new Label();
            cboSide = new ComboBox();
            lblMonoCheckName = new Label();
            lblMonoCheck = new Label();
            lblNote = new Label();
            lblMono = new Label();
            ((System.ComponentModel.ISupportInitialize)trkDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkLevel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLevel).BeginInit();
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
            lblDelay.Location = new Point(20, 72);
            lblDelay.Name = "lblDelay";
            lblDelay.Size = new Size(90, 25);
            lblDelay.TabIndex = 1;
            lblDelay.Text = "Delay";
            //
            // trkDelay
            //
            trkDelay.AutoSize = false;
            trkDelay.BackColor = SystemColors.Window;
            trkDelay.LargeChange = 15;
            trkDelay.Location = new Point(120, 64);
            trkDelay.Maximum = 300;
            trkDelay.Name = "trkDelay";
            trkDelay.Size = new Size(560, 48);
            trkDelay.SmallChange = 3;
            trkDelay.TabIndex = 2;
            trkDelay.TickFrequency = 30;
            //
            // numDelay
            //
            numDelay.DecimalPlaces = 1;
            numDelay.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numDelay.Location = new Point(700, 68);
            numDelay.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numDelay.Minimum = new decimal(new int[] { 0, 0, 0, 65536 });
            numDelay.Name = "numDelay";
            numDelay.Size = new Size(110, 31);
            numDelay.TabIndex = 3;
            numDelay.TextAlign = HorizontalAlignment.Right;
            numDelay.Value = new decimal(new int[] { 120, 0, 0, 65536 });
            //
            // lblDelayUnit
            //
            lblDelayUnit.AutoSize = true;
            lblDelayUnit.Location = new Point(818, 72);
            lblDelayUnit.Name = "lblDelayUnit";
            lblDelayUnit.Size = new Size(36, 25);
            lblDelayUnit.TabIndex = 4;
            lblDelayUnit.Text = "ms";
            //
            // lblLevel
            //
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(20, 134);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(90, 25);
            lblLevel.TabIndex = 5;
            lblLevel.Text = "Level";
            //
            // trkLevel
            //
            trkLevel.AutoSize = false;
            trkLevel.BackColor = SystemColors.Window;
            trkLevel.LargeChange = 5;
            trkLevel.Location = new Point(120, 126);
            trkLevel.Maximum = 100;
            trkLevel.Name = "trkLevel";
            trkLevel.Size = new Size(560, 48);
            trkLevel.SmallChange = 1;
            trkLevel.TabIndex = 6;
            trkLevel.TickFrequency = 10;
            //
            // numLevel
            //
            numLevel.DecimalPlaces = 0;
            numLevel.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numLevel.Location = new Point(700, 130);
            numLevel.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numLevel.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numLevel.Name = "numLevel";
            numLevel.Size = new Size(110, 31);
            numLevel.TabIndex = 7;
            numLevel.TextAlign = HorizontalAlignment.Right;
            numLevel.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // lblLevelUnit
            //
            lblLevelUnit.AutoSize = true;
            lblLevelUnit.Location = new Point(818, 134);
            lblLevelUnit.Name = "lblLevelUnit";
            lblLevelUnit.Size = new Size(36, 25);
            lblLevelUnit.TabIndex = 8;
            lblLevelUnit.Text = "%";
            //
            // lblSide
            //
            lblSide.AutoSize = true;
            lblSide.Location = new Point(20, 200);
            lblSide.Name = "lblSide";
            lblSide.Size = new Size(110, 25);
            lblSide.TabIndex = 9;
            lblSide.Text = "Delayed side";
            //
            // cboSide
            //
            cboSide.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSide.FormattingEnabled = true;
            cboSide.Items.AddRange(new object[] { "Left", "Right" });
            cboSide.Location = new Point(145, 196);
            cboSide.Name = "cboSide";
            cboSide.SelectedIndexChanged += cboSide_SelectedIndexChanged;
            cboSide.Size = new Size(160, 33);
            cboSide.TabIndex = 10;
            //
            // lblMonoCheckName
            //
            lblMonoCheckName.AutoSize = true;
            lblMonoCheckName.Location = new Point(20, 254);
            lblMonoCheckName.Name = "lblMonoCheckName";
            lblMonoCheckName.Size = new Size(110, 25);
            lblMonoCheckName.TabIndex = 11;
            lblMonoCheckName.Text = "Mono check";
            //
            // lblMonoCheck
            //
            lblMonoCheck.AutoSize = true;
            lblMonoCheck.Location = new Point(145, 254);
            lblMonoCheck.Name = "lblMonoCheck";
            lblMonoCheck.Size = new Size(400, 25);
            lblMonoCheck.TabIndex = 12;
            lblMonoCheck.Text = "";
            //
            // lblNote
            //
            lblNote.ForeColor = SystemColors.GrayText;
            lblNote.Location = new Point(20, 300);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(850, 80);
            lblNote.TabIndex = 13;
            lblNote.Text = "Delaying one side makes the sound wider. If it is later played in mono, some notes cancel and it can sound hollow (comb filtering). Autopan moves the sound between the sides, so using both together can weaken this effect.";
            //
            // lblMono
            //
            lblMono.AutoSize = true;
            lblMono.ForeColor = Color.Firebrick;
            lblMono.Location = new Point(150, 19);
            lblMono.Name = "lblMono";
            lblMono.Size = new Size(560, 25);
            lblMono.TabIndex = 14;
            lblMono.Text = "The chosen output is mono. Stereo width needs a stereo output.";
            lblMono.Visible = false;
            //
            // StereoWidthPanel
            //
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(chkEnabled);
            Controls.Add(lblDelay);
            Controls.Add(trkDelay);
            Controls.Add(numDelay);
            Controls.Add(lblDelayUnit);
            Controls.Add(lblLevel);
            Controls.Add(trkLevel);
            Controls.Add(numLevel);
            Controls.Add(lblLevelUnit);
            Controls.Add(lblSide);
            Controls.Add(cboSide);
            Controls.Add(lblMonoCheckName);
            Controls.Add(lblMonoCheck);
            Controls.Add(lblNote);
            Controls.Add(lblMono);
            Name = "StereoWidthPanel";
            Size = new Size(892, 408);
            ((System.ComponentModel.ISupportInitialize)trkDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkLevel).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLevel).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkEnabled;
        private Label lblDelay;
        private TrackBar trkDelay;
        private NumericUpDown numDelay;
        private Label lblDelayUnit;
        private Label lblLevel;
        private TrackBar trkLevel;
        private NumericUpDown numLevel;
        private Label lblLevelUnit;
        private Label lblSide;
        private ComboBox cboSide;
        private Label lblMonoCheckName;
        private Label lblMonoCheck;
        private Label lblNote;
        private Label lblMono;
    }
}
