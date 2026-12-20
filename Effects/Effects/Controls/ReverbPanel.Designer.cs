namespace Effects.Controls
{
    partial class ReverbPanel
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
            lblPreDelay = new Label();
            trkPreDelay = new TrackBar();
            numPreDelay = new NumericUpDown();
            lblPreDelayUnit = new Label();
            lblDecay = new Label();
            trkDecay = new TrackBar();
            numDecay = new NumericUpDown();
            lblDecayUnit = new Label();
            lblSize = new Label();
            trkSize = new TrackBar();
            numSize = new NumericUpDown();
            lblSizeUnit = new Label();
            lblDamping = new Label();
            trkDamping = new TrackBar();
            numDamping = new NumericUpDown();
            lblDampingUnit = new Label();
            lblDiffusion = new Label();
            trkDiffusion = new TrackBar();
            numDiffusion = new NumericUpDown();
            lblDiffusionUnit = new Label();
            lblEarly = new Label();
            trkEarly = new TrackBar();
            numEarly = new NumericUpDown();
            lblEarlyUnit = new Label();
            lblLowCut = new Label();
            trkLowCut = new TrackBar();
            numLowCut = new NumericUpDown();
            lblLowCutUnit = new Label();
            lblHighCut = new Label();
            trkHighCut = new TrackBar();
            numHighCut = new NumericUpDown();
            lblHighCutUnit = new Label();
            lblModulation = new Label();
            trkModulation = new TrackBar();
            numModulation = new NumericUpDown();
            lblModulationUnit = new Label();
            lblWidth = new Label();
            trkWidth = new TrackBar();
            numWidth = new NumericUpDown();
            lblWidthUnit = new Label();
            lblMix = new Label();
            trkMix = new TrackBar();
            numMix = new NumericUpDown();
            lblMixUnit = new Label();
            chkFreeze = new CheckBox();
            lblPresets = new Label();
            btnRoom = new Button();
            btnHall = new Button();
            btnPlate = new Button();
            btnCathedral = new Button();
            lblMono = new Label();
            ((System.ComponentModel.ISupportInitialize)trkPreDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPreDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkDecay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDecay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkDamping).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDamping).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkDiffusion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiffusion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkEarly).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numEarly).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkLowCut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLowCut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkHighCut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHighCut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkModulation).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numModulation).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkMix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMix).BeginInit();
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
            // lblPreDelay
            //
            lblPreDelay.AutoSize = true;
            lblPreDelay.Location = new Point(20, 66);
            lblPreDelay.Name = "lblPreDelay";
            lblPreDelay.Size = new Size(105, 25);
            lblPreDelay.TabIndex = 1;
            lblPreDelay.Text = "Pre-delay";
            //
            // trkPreDelay
            //
            trkPreDelay.AutoSize = false;
            trkPreDelay.BackColor = SystemColors.Window;
            trkPreDelay.LargeChange = 10;
            trkPreDelay.Location = new Point(127, 58);
            trkPreDelay.Maximum = 200;
            trkPreDelay.Name = "trkPreDelay";
            trkPreDelay.Size = new Size(178, 46);
            trkPreDelay.SmallChange = 2;
            trkPreDelay.TabIndex = 2;
            trkPreDelay.TickFrequency = 20;
            //
            // numPreDelay
            //
            numPreDelay.DecimalPlaces = 0;
            numPreDelay.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numPreDelay.Location = new Point(310, 62);
            numPreDelay.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numPreDelay.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numPreDelay.Name = "numPreDelay";
            numPreDelay.Size = new Size(88, 31);
            numPreDelay.TabIndex = 3;
            numPreDelay.TextAlign = HorizontalAlignment.Right;
            numPreDelay.Value = new decimal(new int[] { 25, 0, 0, 0 });
            //
            // lblPreDelayUnit
            //
            lblPreDelayUnit.AutoSize = true;
            lblPreDelayUnit.Location = new Point(401, 66);
            lblPreDelayUnit.Name = "lblPreDelayUnit";
            lblPreDelayUnit.Size = new Size(32, 25);
            lblPreDelayUnit.TabIndex = 4;
            lblPreDelayUnit.Text = "ms";
            //
            // lblDecay
            //
            lblDecay.AutoSize = true;
            lblDecay.Location = new Point(20, 114);
            lblDecay.Name = "lblDecay";
            lblDecay.Size = new Size(105, 25);
            lblDecay.TabIndex = 5;
            lblDecay.Text = "Decay";
            //
            // trkDecay
            //
            trkDecay.AutoSize = false;
            trkDecay.BackColor = SystemColors.Window;
            trkDecay.LargeChange = 50;
            trkDecay.Location = new Point(127, 106);
            trkDecay.Maximum = 1000;
            trkDecay.Name = "trkDecay";
            trkDecay.Size = new Size(178, 46);
            trkDecay.SmallChange = 10;
            trkDecay.TabIndex = 6;
            trkDecay.TickFrequency = 100;
            //
            // numDecay
            //
            numDecay.DecimalPlaces = 1;
            numDecay.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numDecay.Location = new Point(310, 110);
            numDecay.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDecay.Minimum = new decimal(new int[] { 2, 0, 0, 65536 });
            numDecay.Name = "numDecay";
            numDecay.Size = new Size(88, 31);
            numDecay.TabIndex = 7;
            numDecay.TextAlign = HorizontalAlignment.Right;
            numDecay.Value = new decimal(new int[] { 22, 0, 0, 65536 });
            //
            // lblDecayUnit
            //
            lblDecayUnit.AutoSize = true;
            lblDecayUnit.Location = new Point(401, 114);
            lblDecayUnit.Name = "lblDecayUnit";
            lblDecayUnit.Size = new Size(32, 25);
            lblDecayUnit.TabIndex = 8;
            lblDecayUnit.Text = "s";
            //
            // lblSize
            //
            lblSize.AutoSize = true;
            lblSize.Location = new Point(20, 162);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(105, 25);
            lblSize.TabIndex = 9;
            lblSize.Text = "Size";
            //
            // trkSize
            //
            trkSize.AutoSize = false;
            trkSize.BackColor = SystemColors.Window;
            trkSize.LargeChange = 5;
            trkSize.Location = new Point(127, 154);
            trkSize.Maximum = 100;
            trkSize.Name = "trkSize";
            trkSize.Size = new Size(178, 46);
            trkSize.SmallChange = 1;
            trkSize.TabIndex = 10;
            trkSize.TickFrequency = 10;
            //
            // numSize
            //
            numSize.DecimalPlaces = 0;
            numSize.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numSize.Location = new Point(310, 158);
            numSize.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numSize.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numSize.Name = "numSize";
            numSize.Size = new Size(88, 31);
            numSize.TabIndex = 11;
            numSize.TextAlign = HorizontalAlignment.Right;
            numSize.Value = new decimal(new int[] { 65, 0, 0, 0 });
            //
            // lblSizeUnit
            //
            lblSizeUnit.AutoSize = true;
            lblSizeUnit.Location = new Point(401, 162);
            lblSizeUnit.Name = "lblSizeUnit";
            lblSizeUnit.Size = new Size(32, 25);
            lblSizeUnit.TabIndex = 12;
            lblSizeUnit.Text = "%";
            //
            // lblDamping
            //
            lblDamping.AutoSize = true;
            lblDamping.Location = new Point(20, 210);
            lblDamping.Name = "lblDamping";
            lblDamping.Size = new Size(105, 25);
            lblDamping.TabIndex = 13;
            lblDamping.Text = "Damping";
            //
            // trkDamping
            //
            trkDamping.AutoSize = false;
            trkDamping.BackColor = SystemColors.Window;
            trkDamping.LargeChange = 5;
            trkDamping.Location = new Point(127, 202);
            trkDamping.Maximum = 100;
            trkDamping.Name = "trkDamping";
            trkDamping.Size = new Size(178, 46);
            trkDamping.SmallChange = 1;
            trkDamping.TabIndex = 14;
            trkDamping.TickFrequency = 10;
            //
            // numDamping
            //
            numDamping.DecimalPlaces = 0;
            numDamping.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numDamping.Location = new Point(310, 206);
            numDamping.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numDamping.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numDamping.Name = "numDamping";
            numDamping.Size = new Size(88, 31);
            numDamping.TabIndex = 15;
            numDamping.TextAlign = HorizontalAlignment.Right;
            numDamping.Value = new decimal(new int[] { 45, 0, 0, 0 });
            //
            // lblDampingUnit
            //
            lblDampingUnit.AutoSize = true;
            lblDampingUnit.Location = new Point(401, 210);
            lblDampingUnit.Name = "lblDampingUnit";
            lblDampingUnit.Size = new Size(32, 25);
            lblDampingUnit.TabIndex = 16;
            lblDampingUnit.Text = "%";
            //
            // lblDiffusion
            //
            lblDiffusion.AutoSize = true;
            lblDiffusion.Location = new Point(20, 258);
            lblDiffusion.Name = "lblDiffusion";
            lblDiffusion.Size = new Size(105, 25);
            lblDiffusion.TabIndex = 17;
            lblDiffusion.Text = "Diffusion";
            //
            // trkDiffusion
            //
            trkDiffusion.AutoSize = false;
            trkDiffusion.BackColor = SystemColors.Window;
            trkDiffusion.LargeChange = 5;
            trkDiffusion.Location = new Point(127, 250);
            trkDiffusion.Maximum = 100;
            trkDiffusion.Name = "trkDiffusion";
            trkDiffusion.Size = new Size(178, 46);
            trkDiffusion.SmallChange = 1;
            trkDiffusion.TabIndex = 18;
            trkDiffusion.TickFrequency = 10;
            //
            // numDiffusion
            //
            numDiffusion.DecimalPlaces = 0;
            numDiffusion.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numDiffusion.Location = new Point(310, 254);
            numDiffusion.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numDiffusion.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numDiffusion.Name = "numDiffusion";
            numDiffusion.Size = new Size(88, 31);
            numDiffusion.TabIndex = 19;
            numDiffusion.TextAlign = HorizontalAlignment.Right;
            numDiffusion.Value = new decimal(new int[] { 75, 0, 0, 0 });
            //
            // lblDiffusionUnit
            //
            lblDiffusionUnit.AutoSize = true;
            lblDiffusionUnit.Location = new Point(401, 258);
            lblDiffusionUnit.Name = "lblDiffusionUnit";
            lblDiffusionUnit.Size = new Size(32, 25);
            lblDiffusionUnit.TabIndex = 20;
            lblDiffusionUnit.Text = "%";
            //
            // lblEarly
            //
            lblEarly.AutoSize = true;
            lblEarly.Location = new Point(20, 306);
            lblEarly.Name = "lblEarly";
            lblEarly.Size = new Size(105, 25);
            lblEarly.TabIndex = 21;
            lblEarly.Text = "Early refl.";
            //
            // trkEarly
            //
            trkEarly.AutoSize = false;
            trkEarly.BackColor = SystemColors.Window;
            trkEarly.LargeChange = 5;
            trkEarly.Location = new Point(127, 298);
            trkEarly.Maximum = 100;
            trkEarly.Name = "trkEarly";
            trkEarly.Size = new Size(178, 46);
            trkEarly.SmallChange = 1;
            trkEarly.TabIndex = 22;
            trkEarly.TickFrequency = 10;
            //
            // numEarly
            //
            numEarly.DecimalPlaces = 0;
            numEarly.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numEarly.Location = new Point(310, 302);
            numEarly.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numEarly.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numEarly.Name = "numEarly";
            numEarly.Size = new Size(88, 31);
            numEarly.TabIndex = 23;
            numEarly.TextAlign = HorizontalAlignment.Right;
            numEarly.Value = new decimal(new int[] { 35, 0, 0, 0 });
            //
            // lblEarlyUnit
            //
            lblEarlyUnit.AutoSize = true;
            lblEarlyUnit.Location = new Point(401, 306);
            lblEarlyUnit.Name = "lblEarlyUnit";
            lblEarlyUnit.Size = new Size(32, 25);
            lblEarlyUnit.TabIndex = 24;
            lblEarlyUnit.Text = "%";
            //
            // lblLowCut
            //
            lblLowCut.AutoSize = true;
            lblLowCut.Location = new Point(460, 66);
            lblLowCut.Name = "lblLowCut";
            lblLowCut.Size = new Size(105, 25);
            lblLowCut.TabIndex = 25;
            lblLowCut.Text = "Low cut";
            //
            // trkLowCut
            //
            trkLowCut.AutoSize = false;
            trkLowCut.BackColor = SystemColors.Window;
            trkLowCut.LargeChange = 50;
            trkLowCut.Location = new Point(567, 58);
            trkLowCut.Maximum = 1000;
            trkLowCut.Name = "trkLowCut";
            trkLowCut.Size = new Size(178, 46);
            trkLowCut.SmallChange = 10;
            trkLowCut.TabIndex = 26;
            trkLowCut.TickFrequency = 100;
            //
            // numLowCut
            //
            numLowCut.DecimalPlaces = 0;
            numLowCut.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            numLowCut.Location = new Point(750, 62);
            numLowCut.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numLowCut.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
            numLowCut.Name = "numLowCut";
            numLowCut.Size = new Size(88, 31);
            numLowCut.TabIndex = 27;
            numLowCut.TextAlign = HorizontalAlignment.Right;
            numLowCut.Value = new decimal(new int[] { 80, 0, 0, 0 });
            //
            // lblLowCutUnit
            //
            lblLowCutUnit.AutoSize = true;
            lblLowCutUnit.Location = new Point(841, 66);
            lblLowCutUnit.Name = "lblLowCutUnit";
            lblLowCutUnit.Size = new Size(32, 25);
            lblLowCutUnit.TabIndex = 28;
            lblLowCutUnit.Text = "Hz";
            //
            // lblHighCut
            //
            lblHighCut.AutoSize = true;
            lblHighCut.Location = new Point(460, 114);
            lblHighCut.Name = "lblHighCut";
            lblHighCut.Size = new Size(105, 25);
            lblHighCut.TabIndex = 29;
            lblHighCut.Text = "High cut";
            //
            // trkHighCut
            //
            trkHighCut.AutoSize = false;
            trkHighCut.BackColor = SystemColors.Window;
            trkHighCut.LargeChange = 50;
            trkHighCut.Location = new Point(567, 106);
            trkHighCut.Maximum = 1000;
            trkHighCut.Name = "trkHighCut";
            trkHighCut.Size = new Size(178, 46);
            trkHighCut.SmallChange = 10;
            trkHighCut.TabIndex = 30;
            trkHighCut.TickFrequency = 100;
            //
            // numHighCut
            //
            numHighCut.DecimalPlaces = 0;
            numHighCut.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numHighCut.Location = new Point(750, 110);
            numHighCut.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            numHighCut.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            numHighCut.Name = "numHighCut";
            numHighCut.Size = new Size(88, 31);
            numHighCut.TabIndex = 31;
            numHighCut.TextAlign = HorizontalAlignment.Right;
            numHighCut.Value = new decimal(new int[] { 9000, 0, 0, 0 });
            //
            // lblHighCutUnit
            //
            lblHighCutUnit.AutoSize = true;
            lblHighCutUnit.Location = new Point(841, 114);
            lblHighCutUnit.Name = "lblHighCutUnit";
            lblHighCutUnit.Size = new Size(32, 25);
            lblHighCutUnit.TabIndex = 32;
            lblHighCutUnit.Text = "Hz";
            //
            // lblModulation
            //
            lblModulation.AutoSize = true;
            lblModulation.Location = new Point(460, 162);
            lblModulation.Name = "lblModulation";
            lblModulation.Size = new Size(105, 25);
            lblModulation.TabIndex = 33;
            lblModulation.Text = "Modulation";
            //
            // trkModulation
            //
            trkModulation.AutoSize = false;
            trkModulation.BackColor = SystemColors.Window;
            trkModulation.LargeChange = 5;
            trkModulation.Location = new Point(567, 154);
            trkModulation.Maximum = 100;
            trkModulation.Name = "trkModulation";
            trkModulation.Size = new Size(178, 46);
            trkModulation.SmallChange = 1;
            trkModulation.TabIndex = 34;
            trkModulation.TickFrequency = 10;
            //
            // numModulation
            //
            numModulation.DecimalPlaces = 0;
            numModulation.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numModulation.Location = new Point(750, 158);
            numModulation.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numModulation.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numModulation.Name = "numModulation";
            numModulation.Size = new Size(88, 31);
            numModulation.TabIndex = 35;
            numModulation.TextAlign = HorizontalAlignment.Right;
            numModulation.Value = new decimal(new int[] { 20, 0, 0, 0 });
            //
            // lblModulationUnit
            //
            lblModulationUnit.AutoSize = true;
            lblModulationUnit.Location = new Point(841, 162);
            lblModulationUnit.Name = "lblModulationUnit";
            lblModulationUnit.Size = new Size(32, 25);
            lblModulationUnit.TabIndex = 36;
            lblModulationUnit.Text = "%";
            //
            // lblWidth
            //
            lblWidth.AutoSize = true;
            lblWidth.Location = new Point(460, 210);
            lblWidth.Name = "lblWidth";
            lblWidth.Size = new Size(105, 25);
            lblWidth.TabIndex = 37;
            lblWidth.Text = "Width";
            //
            // trkWidth
            //
            trkWidth.AutoSize = false;
            trkWidth.BackColor = SystemColors.Window;
            trkWidth.LargeChange = 5;
            trkWidth.Location = new Point(567, 202);
            trkWidth.Maximum = 100;
            trkWidth.Name = "trkWidth";
            trkWidth.Size = new Size(178, 46);
            trkWidth.SmallChange = 1;
            trkWidth.TabIndex = 38;
            trkWidth.TickFrequency = 10;
            //
            // numWidth
            //
            numWidth.DecimalPlaces = 0;
            numWidth.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numWidth.Location = new Point(750, 206);
            numWidth.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numWidth.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numWidth.Name = "numWidth";
            numWidth.Size = new Size(88, 31);
            numWidth.TabIndex = 39;
            numWidth.TextAlign = HorizontalAlignment.Right;
            numWidth.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // lblWidthUnit
            //
            lblWidthUnit.AutoSize = true;
            lblWidthUnit.Location = new Point(841, 210);
            lblWidthUnit.Name = "lblWidthUnit";
            lblWidthUnit.Size = new Size(32, 25);
            lblWidthUnit.TabIndex = 40;
            lblWidthUnit.Text = "%";
            //
            // lblMix
            //
            lblMix.AutoSize = true;
            lblMix.Location = new Point(460, 258);
            lblMix.Name = "lblMix";
            lblMix.Size = new Size(105, 25);
            lblMix.TabIndex = 41;
            lblMix.Text = "Mix";
            //
            // trkMix
            //
            trkMix.AutoSize = false;
            trkMix.BackColor = SystemColors.Window;
            trkMix.LargeChange = 5;
            trkMix.Location = new Point(567, 250);
            trkMix.Maximum = 100;
            trkMix.Name = "trkMix";
            trkMix.Size = new Size(178, 46);
            trkMix.SmallChange = 1;
            trkMix.TabIndex = 42;
            trkMix.TickFrequency = 10;
            //
            // numMix
            //
            numMix.DecimalPlaces = 0;
            numMix.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numMix.Location = new Point(750, 254);
            numMix.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numMix.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numMix.Name = "numMix";
            numMix.Size = new Size(88, 31);
            numMix.TabIndex = 43;
            numMix.TextAlign = HorizontalAlignment.Right;
            numMix.Value = new decimal(new int[] { 35, 0, 0, 0 });
            //
            // lblMixUnit
            //
            lblMixUnit.AutoSize = true;
            lblMixUnit.Location = new Point(841, 258);
            lblMixUnit.Name = "lblMixUnit";
            lblMixUnit.Size = new Size(32, 25);
            lblMixUnit.TabIndex = 44;
            lblMixUnit.Text = "%";
            //
            // chkFreeze
            //
            chkFreeze.AutoSize = true;
            chkFreeze.CheckedChanged += chkFreeze_CheckedChanged;
            chkFreeze.Location = new Point(463, 304);
            chkFreeze.Name = "chkFreeze";
            chkFreeze.Size = new Size(230, 29);
            chkFreeze.TabIndex = 45;
            chkFreeze.Text = "Freeze (hold the present tail)";
            chkFreeze.UseVisualStyleBackColor = true;
            //
            // lblPresets
            //
            lblPresets.AutoSize = true;
            lblPresets.Location = new Point(20, 360);
            lblPresets.Name = "lblPresets";
            lblPresets.Size = new Size(68, 25);
            lblPresets.TabIndex = 46;
            lblPresets.Text = "Presets";
            //
            // btnRoom
            //
            btnRoom.Click += btnRoom_Click;
            btnRoom.Location = new Point(127, 353);
            btnRoom.Name = "btnRoom";
            btnRoom.Size = new Size(120, 39);
            btnRoom.TabIndex = 47;
            btnRoom.Text = "Small room";
            btnRoom.UseVisualStyleBackColor = true;
            //
            // btnHall
            //
            btnHall.Click += btnHall_Click;
            btnHall.Location = new Point(253, 353);
            btnHall.Name = "btnHall";
            btnHall.Size = new Size(90, 39);
            btnHall.TabIndex = 48;
            btnHall.Text = "Hall";
            btnHall.UseVisualStyleBackColor = true;
            //
            // btnPlate
            //
            btnPlate.Click += btnPlate_Click;
            btnPlate.Location = new Point(349, 353);
            btnPlate.Name = "btnPlate";
            btnPlate.Size = new Size(90, 39);
            btnPlate.TabIndex = 49;
            btnPlate.Text = "Plate";
            btnPlate.UseVisualStyleBackColor = true;
            //
            // btnCathedral
            //
            btnCathedral.Click += btnCathedral_Click;
            btnCathedral.Location = new Point(445, 353);
            btnCathedral.Name = "btnCathedral";
            btnCathedral.Size = new Size(110, 39);
            btnCathedral.TabIndex = 50;
            btnCathedral.Text = "Cathedral";
            btnCathedral.UseVisualStyleBackColor = true;
            //
            // lblMono
            //
            lblMono.AutoSize = true;
            lblMono.ForeColor = Color.Firebrick;
            lblMono.Location = new Point(150, 19);
            lblMono.Name = "lblMono";
            lblMono.Size = new Size(560, 25);
            lblMono.TabIndex = 51;
            lblMono.Text = "The chosen output is mono. Width needs a stereo output.";
            lblMono.Visible = false;
            //
            // ReverbPanel
            //
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(chkEnabled);
            Controls.Add(lblPreDelay);
            Controls.Add(trkPreDelay);
            Controls.Add(numPreDelay);
            Controls.Add(lblPreDelayUnit);
            Controls.Add(lblDecay);
            Controls.Add(trkDecay);
            Controls.Add(numDecay);
            Controls.Add(lblDecayUnit);
            Controls.Add(lblSize);
            Controls.Add(trkSize);
            Controls.Add(numSize);
            Controls.Add(lblSizeUnit);
            Controls.Add(lblDamping);
            Controls.Add(trkDamping);
            Controls.Add(numDamping);
            Controls.Add(lblDampingUnit);
            Controls.Add(lblDiffusion);
            Controls.Add(trkDiffusion);
            Controls.Add(numDiffusion);
            Controls.Add(lblDiffusionUnit);
            Controls.Add(lblEarly);
            Controls.Add(trkEarly);
            Controls.Add(numEarly);
            Controls.Add(lblEarlyUnit);
            Controls.Add(lblLowCut);
            Controls.Add(trkLowCut);
            Controls.Add(numLowCut);
            Controls.Add(lblLowCutUnit);
            Controls.Add(lblHighCut);
            Controls.Add(trkHighCut);
            Controls.Add(numHighCut);
            Controls.Add(lblHighCutUnit);
            Controls.Add(lblModulation);
            Controls.Add(trkModulation);
            Controls.Add(numModulation);
            Controls.Add(lblModulationUnit);
            Controls.Add(lblWidth);
            Controls.Add(trkWidth);
            Controls.Add(numWidth);
            Controls.Add(lblWidthUnit);
            Controls.Add(lblMix);
            Controls.Add(trkMix);
            Controls.Add(numMix);
            Controls.Add(lblMixUnit);
            Controls.Add(chkFreeze);
            Controls.Add(lblPresets);
            Controls.Add(btnRoom);
            Controls.Add(btnHall);
            Controls.Add(btnPlate);
            Controls.Add(btnCathedral);
            Controls.Add(lblMono);
            Name = "ReverbPanel";
            Size = new Size(892, 408);
            ((System.ComponentModel.ISupportInitialize)trkPreDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPreDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkDecay).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDecay).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkDamping).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDamping).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkDiffusion).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiffusion).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkEarly).EndInit();
            ((System.ComponentModel.ISupportInitialize)numEarly).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkLowCut).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLowCut).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkHighCut).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHighCut).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkModulation).EndInit();
            ((System.ComponentModel.ISupportInitialize)numModulation).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkMix).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMix).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkEnabled;
        private Label lblPreDelay;
        private TrackBar trkPreDelay;
        private NumericUpDown numPreDelay;
        private Label lblPreDelayUnit;
        private Label lblDecay;
        private TrackBar trkDecay;
        private NumericUpDown numDecay;
        private Label lblDecayUnit;
        private Label lblSize;
        private TrackBar trkSize;
        private NumericUpDown numSize;
        private Label lblSizeUnit;
        private Label lblDamping;
        private TrackBar trkDamping;
        private NumericUpDown numDamping;
        private Label lblDampingUnit;
        private Label lblDiffusion;
        private TrackBar trkDiffusion;
        private NumericUpDown numDiffusion;
        private Label lblDiffusionUnit;
        private Label lblEarly;
        private TrackBar trkEarly;
        private NumericUpDown numEarly;
        private Label lblEarlyUnit;
        private Label lblLowCut;
        private TrackBar trkLowCut;
        private NumericUpDown numLowCut;
        private Label lblLowCutUnit;
        private Label lblHighCut;
        private TrackBar trkHighCut;
        private NumericUpDown numHighCut;
        private Label lblHighCutUnit;
        private Label lblModulation;
        private TrackBar trkModulation;
        private NumericUpDown numModulation;
        private Label lblModulationUnit;
        private Label lblWidth;
        private TrackBar trkWidth;
        private NumericUpDown numWidth;
        private Label lblWidthUnit;
        private Label lblMix;
        private TrackBar trkMix;
        private NumericUpDown numMix;
        private Label lblMixUnit;
        private CheckBox chkFreeze;
        private Label lblPresets;
        private Button btnRoom;
        private Button btnHall;
        private Button btnPlate;
        private Button btnCathedral;
        private Label lblMono;
    }
}
