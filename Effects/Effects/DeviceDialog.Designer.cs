namespace Effects
{
    partial class DeviceDialog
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblInputs = new Label();
            lvwInputs = new ListView();
            colInName = new ColumnHeader();
            colInConnection = new ColumnHeader();
            colInRate = new ColumnHeader();
            colInChannels = new ColumnHeader();
            colInState = new ColumnHeader();
            lblOutputs = new Label();
            lvwOutputs = new ListView();
            colOutName = new ColumnHeader();
            colOutConnection = new ColumnHeader();
            colOutRate = new ColumnHeader();
            colOutChannels = new ColumnHeader();
            colOutState = new ColumnHeader();
            lblBuffer = new Label();
            cboBuffer = new ComboBox();
            lblBufferUnit = new Label();
            chkExclusive = new CheckBox();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            //
            // lblInputs
            //
            lblInputs.AutoSize = true;
            lblInputs.Location = new Point(20, 15);
            lblInputs.Name = "lblInputs";
            lblInputs.Size = new Size(54, 25);
            lblInputs.TabIndex = 0;
            lblInputs.Text = "Input";
            //
            // lvwInputs
            //
            lvwInputs.Columns.AddRange(new ColumnHeader[] { colInName, colInConnection, colInRate, colInChannels, colInState });
            lvwInputs.FullRowSelect = true;
            lvwInputs.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvwInputs.Location = new Point(20, 45);
            lvwInputs.MultiSelect = false;
            lvwInputs.Name = "lvwInputs";
            lvwInputs.Size = new Size(960, 190);
            lvwInputs.TabIndex = 1;
            lvwInputs.UseCompatibleStateImageBehavior = false;
            lvwInputs.View = View.Details;
            lvwInputs.SelectedIndexChanged += List_SelectedIndexChanged;
            //
            // colInName
            //
            colInName.Text = "Device";
            colInName.Width = 430;
            //
            // colInConnection
            //
            colInConnection.Text = "Connection";
            colInConnection.Width = 120;
            //
            // colInRate
            //
            colInRate.Text = "Sample rate";
            colInRate.Width = 120;
            //
            // colInChannels
            //
            colInChannels.Text = "Channels";
            colInChannels.Width = 110;
            //
            // colInState
            //
            colInState.Text = "Status";
            colInState.Width = 145;
            //
            // lblOutputs
            //
            lblOutputs.AutoSize = true;
            lblOutputs.Location = new Point(20, 250);
            lblOutputs.Name = "lblOutputs";
            lblOutputs.Size = new Size(69, 25);
            lblOutputs.TabIndex = 2;
            lblOutputs.Text = "Output";
            //
            // lvwOutputs
            //
            lvwOutputs.Columns.AddRange(new ColumnHeader[] { colOutName, colOutConnection, colOutRate, colOutChannels, colOutState });
            lvwOutputs.FullRowSelect = true;
            lvwOutputs.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvwOutputs.Location = new Point(20, 280);
            lvwOutputs.MultiSelect = false;
            lvwOutputs.Name = "lvwOutputs";
            lvwOutputs.Size = new Size(960, 190);
            lvwOutputs.TabIndex = 3;
            lvwOutputs.UseCompatibleStateImageBehavior = false;
            lvwOutputs.View = View.Details;
            lvwOutputs.SelectedIndexChanged += List_SelectedIndexChanged;
            //
            // colOutName
            //
            colOutName.Text = "Device";
            colOutName.Width = 430;
            //
            // colOutConnection
            //
            colOutConnection.Text = "Connection";
            colOutConnection.Width = 120;
            //
            // colOutRate
            //
            colOutRate.Text = "Sample rate";
            colOutRate.Width = 120;
            //
            // colOutChannels
            //
            colOutChannels.Text = "Channels";
            colOutChannels.Width = 110;
            //
            // colOutState
            //
            colOutState.Text = "Status";
            colOutState.Width = 145;
            //
            // lblBuffer
            //
            lblBuffer.AutoSize = true;
            lblBuffer.Location = new Point(20, 494);
            lblBuffer.Name = "lblBuffer";
            lblBuffer.Size = new Size(58, 25);
            lblBuffer.TabIndex = 4;
            lblBuffer.Text = "Buffer";
            //
            // cboBuffer
            //
            cboBuffer.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBuffer.FormattingEnabled = true;
            cboBuffer.Location = new Point(95, 490);
            cboBuffer.Name = "cboBuffer";
            cboBuffer.Size = new Size(90, 33);
            cboBuffer.TabIndex = 5;
            //
            // lblBufferUnit
            //
            lblBufferUnit.AutoSize = true;
            lblBufferUnit.Location = new Point(191, 494);
            lblBufferUnit.Name = "lblBufferUnit";
            lblBufferUnit.Size = new Size(450, 25);
            lblBufferUnit.TabIndex = 6;
            lblBufferUnit.Text = "ms (lower means less delay, but more risk of dropouts)";
            //
            // chkExclusive
            //
            chkExclusive.AutoSize = true;
            chkExclusive.Location = new Point(20, 538);
            chkExclusive.Name = "chkExclusive";
            chkExclusive.Size = new Size(700, 29);
            chkExclusive.TabIndex = 7;
            chkExclusive.Text = "Exclusive mode (less delay, but other programs cannot use these devices)";
            chkExclusive.UseVisualStyleBackColor = true;
            //
            // btnOk
            //
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(720, 590);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(125, 42);
            btnOk.TabIndex = 8;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(855, 590);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(125, 42);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // DeviceDialog
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(1000, 650);
            Controls.Add(lblInputs);
            Controls.Add(lvwInputs);
            Controls.Add(lblOutputs);
            Controls.Add(lvwOutputs);
            Controls.Add(lblBuffer);
            Controls.Add(cboBuffer);
            Controls.Add(lblBufferUnit);
            Controls.Add(chkExclusive);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DeviceDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configure Input/Output";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInputs;
        private ListView lvwInputs;
        private ColumnHeader colInName;
        private ColumnHeader colInConnection;
        private ColumnHeader colInRate;
        private ColumnHeader colInChannels;
        private ColumnHeader colInState;
        private Label lblOutputs;
        private ListView lvwOutputs;
        private ColumnHeader colOutName;
        private ColumnHeader colOutConnection;
        private ColumnHeader colOutRate;
        private ColumnHeader colOutChannels;
        private ColumnHeader colOutState;
        private Label lblBuffer;
        private ComboBox cboBuffer;
        private Label lblBufferUnit;
        private CheckBox chkExclusive;
        private Button btnOk;
        private Button btnCancel;
    }
}
