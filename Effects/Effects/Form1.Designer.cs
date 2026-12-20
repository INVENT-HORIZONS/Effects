namespace Effects
{
    partial class frmEffects
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            mnuMain = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            mnuAudio = new ToolStripMenuItem();
            mnuConfigure = new ToolStripMenuItem();
            pnlTop = new Panel();
            lblInput = new Label();
            lblOutput = new Label();
            btnStart = new Button();
            lblInputDevice = new Label();
            lblOutputDevice = new Label();
            lblMode = new Label();
            lblFallback = new Label();
            lblVolume = new Label();
            trkVolume = new TrackBar();
            lblVolumeValue = new Label();
            lblInputLevel = new Label();
            mtrInput = new Effects.Controls.LevelMeter();
            lblOutputLevel = new Label();
            mtrOutput = new Effects.Controls.LevelMeter();
            tabEffects = new TabControl();
            tabAutopan = new TabPage();
            autopanPanel = new Effects.Controls.AutopanPanel();
            tabChorus = new TabPage();
            chorusPanel = new Effects.Controls.ChorusPanel();
            tabReverb = new TabPage();
            reverbPanel = new Effects.Controls.ReverbPanel();
            tabWidth = new TabPage();
            widthPanel = new Effects.Controls.StereoWidthPanel();
            tabPhaser = new TabPage();
            phaserPanel = new Effects.Controls.PhaserPanel();
            tabFlanger = new TabPage();
            flangerPanel = new Effects.Controls.FlangerPanel();
            tabEcho = new TabPage();
            echoPanel = new Effects.Controls.EchoPanel();
            lblStatus = new Label();
            tmrMeters = new System.Windows.Forms.Timer(components);
            mnuMain.SuspendLayout();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkVolume).BeginInit();
            tabEffects.SuspendLayout();
            tabAutopan.SuspendLayout();
            tabChorus.SuspendLayout();
            tabReverb.SuspendLayout();
            tabWidth.SuspendLayout();
            tabPhaser.SuspendLayout();
            tabFlanger.SuspendLayout();
            tabEcho.SuspendLayout();
            SuspendLayout();
            //
            // mnuMain
            //
            mnuMain.ImageScalingSize = new Size(24, 24);
            mnuMain.Items.AddRange(new ToolStripItem[] { mnuFile, mnuAudio });
            mnuMain.Location = new Point(0, 0);
            mnuMain.Name = "mnuMain";
            mnuMain.Size = new Size(900, 33);
            mnuMain.TabIndex = 3;
            //
            // mnuFile
            //
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuExit });
            mnuFile.Name = "mnuFile";
            mnuFile.Size = new Size(54, 29);
            mnuFile.Text = "&File";
            //
            // mnuExit
            //
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(141, 34);
            mnuExit.Text = "E&xit";
            mnuExit.Click += mnuExit_Click;
            //
            // mnuAudio
            //
            mnuAudio.DropDownItems.AddRange(new ToolStripItem[] { mnuConfigure });
            mnuAudio.Name = "mnuAudio";
            mnuAudio.Size = new Size(76, 29);
            mnuAudio.Text = "&Audio";
            //
            // mnuConfigure
            //
            mnuConfigure.Name = "mnuConfigure";
            mnuConfigure.Size = new Size(310, 34);
            mnuConfigure.Text = "&Configure Input/Output...";
            mnuConfigure.Click += mnuConfigure_Click;
            //
            // pnlTop
            //
            pnlTop.Controls.Add(lblInput);
            pnlTop.Controls.Add(lblOutput);
            pnlTop.Controls.Add(btnStart);
            pnlTop.Controls.Add(lblInputDevice);
            pnlTop.Controls.Add(lblOutputDevice);
            pnlTop.Controls.Add(lblMode);
            pnlTop.Controls.Add(lblFallback);
            pnlTop.Controls.Add(lblVolume);
            pnlTop.Controls.Add(trkVolume);
            pnlTop.Controls.Add(lblVolumeValue);
            pnlTop.Controls.Add(lblInputLevel);
            pnlTop.Controls.Add(mtrInput);
            pnlTop.Controls.Add(lblOutputLevel);
            pnlTop.Controls.Add(mtrOutput);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 33);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(900, 285);
            pnlTop.TabIndex = 0;
            //
            // lblInput
            //
            lblInput.AutoSize = true;
            lblInput.Location = new Point(20, 18);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(54, 25);
            lblInput.TabIndex = 0;
            lblInput.Text = "Input";
            //
            // lblOutput
            //
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(20, 50);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(69, 25);
            lblOutput.TabIndex = 2;
            lblOutput.Text = "Output";
            //
            // btnStart
            //
            btnStart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStart.Location = new Point(740, 17);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(140, 81);
            btnStart.TabIndex = 4;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            //
            // lblInputDevice
            //
            lblInputDevice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblInputDevice.AutoEllipsis = true;
            lblInputDevice.Location = new Point(145, 18);
            lblInputDevice.Name = "lblInputDevice";
            lblInputDevice.Size = new Size(575, 25);
            lblInputDevice.TabIndex = 1;
            lblInputDevice.Text = "None found";
            //
            // lblOutputDevice
            //
            lblOutputDevice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblOutputDevice.AutoEllipsis = true;
            lblOutputDevice.Location = new Point(145, 50);
            lblOutputDevice.Name = "lblOutputDevice";
            lblOutputDevice.Size = new Size(575, 25);
            lblOutputDevice.TabIndex = 3;
            lblOutputDevice.Text = "None found";
            //
            // lblMode
            //
            lblMode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMode.AutoEllipsis = true;
            lblMode.Location = new Point(145, 82);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(575, 25);
            lblMode.TabIndex = 5;
            lblMode.Text = "20 ms buffer, shared mode";
            //
            // lblFallback
            //
            lblFallback.AutoSize = true;
            lblFallback.ForeColor = Color.Firebrick;
            lblFallback.Location = new Point(145, 110);
            lblFallback.Name = "lblFallback";
            lblFallback.Size = new Size(0, 25);
            lblFallback.TabIndex = 16;
            lblFallback.Visible = false;
            //
            // lblVolume
            //
            lblVolume.AutoSize = true;
            lblVolume.Location = new Point(20, 150);
            lblVolume.Name = "lblVolume";
            lblVolume.Size = new Size(72, 25);
            lblVolume.TabIndex = 9;
            lblVolume.Text = "Volume";
            //
            // trkVolume
            //
            trkVolume.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            trkVolume.LargeChange = 10;
            trkVolume.Location = new Point(133, 142);
            trkVolume.Maximum = 100;
            trkVolume.Name = "trkVolume";
            trkVolume.Size = new Size(599, 69);
            trkVolume.TabIndex = 10;
            trkVolume.TickFrequency = 10;
            trkVolume.ValueChanged += trkVolume_ValueChanged;
            //
            // lblVolumeValue
            //
            lblVolumeValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVolumeValue.Location = new Point(740, 150);
            lblVolumeValue.Name = "lblVolumeValue";
            lblVolumeValue.Size = new Size(140, 25);
            lblVolumeValue.TabIndex = 11;
            lblVolumeValue.Text = "Silent";
            //
            // lblInputLevel
            //
            lblInputLevel.AutoSize = true;
            lblInputLevel.Location = new Point(20, 213);
            lblInputLevel.Name = "lblInputLevel";
            lblInputLevel.Size = new Size(94, 25);
            lblInputLevel.TabIndex = 12;
            lblInputLevel.Text = "Input level";
            //
            // mtrInput
            //
            mtrInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            mtrInput.Location = new Point(145, 213);
            mtrInput.Name = "mtrInput";
            mtrInput.Size = new Size(735, 27);
            mtrInput.TabIndex = 13;
            //
            // lblOutputLevel
            //
            lblOutputLevel.AutoSize = true;
            lblOutputLevel.Location = new Point(20, 249);
            lblOutputLevel.Name = "lblOutputLevel";
            lblOutputLevel.Size = new Size(109, 25);
            lblOutputLevel.TabIndex = 14;
            lblOutputLevel.Text = "Output level";
            //
            // mtrOutput
            //
            mtrOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            mtrOutput.Location = new Point(145, 249);
            mtrOutput.Name = "mtrOutput";
            mtrOutput.Size = new Size(735, 27);
            mtrOutput.TabIndex = 15;
            //
            // tabEffects
            //
            tabEffects.Controls.Add(tabAutopan);
            tabEffects.Controls.Add(tabChorus);
            tabEffects.Controls.Add(tabPhaser);
            tabEffects.Controls.Add(tabFlanger);
            tabEffects.Controls.Add(tabEcho);
            tabEffects.Controls.Add(tabReverb);
            tabEffects.Controls.Add(tabWidth);
            tabEffects.Dock = DockStyle.Fill;
            tabEffects.Location = new Point(0, 318);
            tabEffects.Name = "tabEffects";
            tabEffects.SelectedIndex = 0;
            tabEffects.ShowToolTips = true;
            tabEffects.Size = new Size(900, 446);
            tabEffects.TabIndex = 1;
            //
            // tabAutopan
            //
            tabAutopan.Controls.Add(autopanPanel);
            tabAutopan.Location = new Point(4, 34);
            tabAutopan.Name = "tabAutopan";
            tabAutopan.Size = new Size(892, 408);
            tabAutopan.TabIndex = 0;
            tabAutopan.Text = "Autopan";
            tabAutopan.UseVisualStyleBackColor = true;
            //
            // autopanPanel
            //
            autopanPanel.Dock = DockStyle.Fill;
            autopanPanel.Location = new Point(0, 0);
            autopanPanel.Name = "autopanPanel";
            autopanPanel.Size = new Size(892, 408);
            autopanPanel.TabIndex = 0;
            autopanPanel.EffectEnabledChanged += autopanPanel_EffectEnabledChanged;
            //
            // tabChorus
            //
            tabChorus.Controls.Add(chorusPanel);
            tabChorus.Location = new Point(4, 34);
            tabChorus.Name = "tabChorus";
            tabChorus.Size = new Size(892, 408);
            tabChorus.TabIndex = 1;
            tabChorus.Text = "Chorus";
            tabChorus.UseVisualStyleBackColor = true;
            //
            // chorusPanel
            //
            chorusPanel.Dock = DockStyle.Fill;
            chorusPanel.Location = new Point(0, 0);
            chorusPanel.Name = "chorusPanel";
            chorusPanel.Size = new Size(892, 408);
            chorusPanel.TabIndex = 0;
            chorusPanel.EffectEnabledChanged += chorusPanel_EffectEnabledChanged;
            //
            // tabReverb
            //
            tabReverb.Controls.Add(reverbPanel);
            tabReverb.Location = new Point(4, 34);
            tabReverb.Name = "tabReverb";
            tabReverb.Size = new Size(892, 408);
            tabReverb.TabIndex = 5;
            tabReverb.Text = "Reverb";
            tabReverb.UseVisualStyleBackColor = true;
            //
            // reverbPanel
            //
            reverbPanel.Dock = DockStyle.Fill;
            reverbPanel.Location = new Point(0, 0);
            reverbPanel.Name = "reverbPanel";
            reverbPanel.Size = new Size(892, 408);
            reverbPanel.TabIndex = 0;
            reverbPanel.EffectEnabledChanged += reverbPanel_EffectEnabledChanged;
            //
            // tabWidth
            //
            tabWidth.Controls.Add(widthPanel);
            tabWidth.Location = new Point(4, 34);
            tabWidth.Name = "tabWidth";
            tabWidth.Size = new Size(892, 408);
            tabWidth.TabIndex = 6;
            tabWidth.Text = "Stereo Width";
            tabWidth.ToolTipText = "Plays one side slightly late (the Haas effect). Autopan and this can work against each other.";
            tabWidth.UseVisualStyleBackColor = true;
            //
            // widthPanel
            //
            widthPanel.Dock = DockStyle.Fill;
            widthPanel.Location = new Point(0, 0);
            widthPanel.Name = "widthPanel";
            widthPanel.Size = new Size(892, 408);
            widthPanel.TabIndex = 0;
            widthPanel.EffectEnabledChanged += widthPanel_EffectEnabledChanged;
            //
            // tabPhaser
            //
            tabPhaser.Controls.Add(phaserPanel);
            tabPhaser.Location = new Point(4, 34);
            tabPhaser.Name = "tabPhaser";
            tabPhaser.Size = new Size(892, 408);
            tabPhaser.TabIndex = 2;
            tabPhaser.Text = "Phaser";
            tabPhaser.UseVisualStyleBackColor = true;
            //
            // phaserPanel
            //
            phaserPanel.Dock = DockStyle.Fill;
            phaserPanel.Location = new Point(0, 0);
            phaserPanel.Name = "phaserPanel";
            phaserPanel.Size = new Size(892, 408);
            phaserPanel.TabIndex = 0;
            phaserPanel.EffectEnabledChanged += phaserPanel_EffectEnabledChanged;
            //
            // tabFlanger
            //
            tabFlanger.Controls.Add(flangerPanel);
            tabFlanger.Location = new Point(4, 34);
            tabFlanger.Name = "tabFlanger";
            tabFlanger.Size = new Size(892, 408);
            tabFlanger.TabIndex = 3;
            tabFlanger.Text = "Flanger";
            tabFlanger.UseVisualStyleBackColor = true;
            //
            // flangerPanel
            //
            flangerPanel.Dock = DockStyle.Fill;
            flangerPanel.Location = new Point(0, 0);
            flangerPanel.Name = "flangerPanel";
            flangerPanel.Size = new Size(892, 408);
            flangerPanel.TabIndex = 0;
            flangerPanel.EffectEnabledChanged += flangerPanel_EffectEnabledChanged;
            //
            // tabEcho
            //
            tabEcho.Controls.Add(echoPanel);
            tabEcho.Location = new Point(4, 34);
            tabEcho.Name = "tabEcho";
            tabEcho.Size = new Size(892, 408);
            tabEcho.TabIndex = 4;
            tabEcho.Text = "Echo";
            tabEcho.UseVisualStyleBackColor = true;
            //
            // echoPanel
            //
            echoPanel.Dock = DockStyle.Fill;
            echoPanel.Location = new Point(0, 0);
            echoPanel.Name = "echoPanel";
            echoPanel.Size = new Size(892, 408);
            echoPanel.TabIndex = 0;
            echoPanel.EffectEnabledChanged += echoPanel_EffectEnabledChanged;
            //
            // lblStatus
            //
            lblStatus.AutoEllipsis = true;
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Location = new Point(0, 764);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(12, 0, 12, 0);
            lblStatus.Size = new Size(900, 32);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Stopped";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // tmrMeters
            //
            tmrMeters.Interval = 40;
            tmrMeters.Tick += tmrMeters_Tick;
            //
            // frmEffects
            //
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 796);
            Controls.Add(tabEffects);
            Controls.Add(lblStatus);
            Controls.Add(pnlTop);
            Controls.Add(mnuMain);
            MainMenuStrip = mnuMain;
            MinimumSize = new Size(922, 852);
            Name = "frmEffects";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PC Card Audio Effects";
            mnuMain.ResumeLayout(false);
            mnuMain.PerformLayout();
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkVolume).EndInit();
            tabEffects.ResumeLayout(false);
            tabAutopan.ResumeLayout(false);
            tabChorus.ResumeLayout(false);
            tabReverb.ResumeLayout(false);
            tabWidth.ResumeLayout(false);
            tabPhaser.ResumeLayout(false);
            tabFlanger.ResumeLayout(false);
            tabEcho.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTop;
        private Label lblInput;
        private Label lblOutput;
        private Button btnStart;
        private Label lblInputDevice;
        private Label lblOutputDevice;
        private Label lblMode;
        private Label lblFallback;
        private Label lblVolume;
        private MenuStrip mnuMain;
        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuAudio;
        private ToolStripMenuItem mnuConfigure;
        private TrackBar trkVolume;
        private Label lblVolumeValue;
        private Label lblInputLevel;
        private Effects.Controls.LevelMeter mtrInput;
        private Label lblOutputLevel;
        private Effects.Controls.LevelMeter mtrOutput;
        private TabControl tabEffects;
        private TabPage tabAutopan;
        private Effects.Controls.AutopanPanel autopanPanel;
        private TabPage tabChorus;
        private Effects.Controls.ChorusPanel chorusPanel;
        private TabPage tabReverb;
        private Effects.Controls.ReverbPanel reverbPanel;
        private TabPage tabWidth;
        private Effects.Controls.StereoWidthPanel widthPanel;
        private TabPage tabPhaser;
        private Effects.Controls.PhaserPanel phaserPanel;
        private TabPage tabFlanger;
        private Effects.Controls.FlangerPanel flangerPanel;
        private TabPage tabEcho;
        private Effects.Controls.EchoPanel echoPanel;
        private Label lblStatus;
        private System.Windows.Forms.Timer tmrMeters;
    }
}
