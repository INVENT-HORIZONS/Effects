// Audio > Configure Input/Output: lists every input and output device Windows reports, USB ones included, and
// sets the buffer and sharing mode. The lists update by themselves when a device is plugged in or removed.
using Effects.Audio;

namespace Effects
{
    public partial class DeviceDialog : Form
    {
        private readonly AudioSettings original;

        public DeviceDialog(AudioSettings settings)
        {
            InitializeComponent();
            original = settings;
            foreach (int choice in AudioSettings.BufferChoices)
            {
                cboBuffer.Items.Add(choice);
            }
            cboBuffer.SelectedItem = settings.BufferMs;
            chkExclusive.Checked = settings.Exclusive;
        }

        /// <summary>The settings as shown in the dialog.</summary>
        public AudioSettings Settings => original with
        {
            InputId = SelectedDevice(lvwInputs)?.Id ?? original.InputId,
            OutputId = SelectedDevice(lvwOutputs)?.Id ?? original.OutputId,
            BufferMs = (int)cboBuffer.SelectedItem!,
            Exclusive = chkExclusive.Checked
        };

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RefreshLists();
            AudioDevices.DevicesChanged += AudioDevices_DevicesChanged;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            AudioDevices.DevicesChanged -= AudioDevices_DevicesChanged;
            base.OnFormClosed(e);
        }

        private void AudioDevices_DevicesChanged(object? sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }
            try
            {
                BeginInvoke(RefreshLists);
            }
            catch (InvalidOperationException)
            {
                // The dialog closed in between
            }
        }

        private void RefreshLists()
        {
            try
            {
                List<AudioDeviceDetails> devices = AudioDevices.GetAllDeviceDetails(includeNotPresent: false);
                FillList(lvwInputs, devices.Where(d => d.Kind == DeviceKind.Input), original.InputId);
                FillList(lvwOutputs, devices.Where(d => d.Kind == DeviceKind.Output), original.OutputId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not list the audio devices", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            UpdateOk();
        }

        /// <summary>Refills a list. Keeps the current choice if it is still connected, then the saved one, then the Windows default.</summary>
        private static void FillList(ListView list, IEnumerable<AudioDeviceDetails> devices, string? savedId)
        {
            string? currentId = SelectedDevice(list)?.Id;
            list.BeginUpdate();
            list.Items.Clear();
            foreach (AudioDeviceDetails device in devices)
            {
                string rate = device.SampleRate > 0 ? $"{device.SampleRate:N0} Hz" : "";
                string channels = device.Channels > 0 ? AudioDevices.DescribeChannels(device.Channels) : "";
                string state = device.State + (device.DefaultRole.StartsWith("Default,") || device.DefaultRole == "Default" ? ", default" : "");
                list.Items.Add(new ListViewItem([device.Name, device.Connection, rate, channels, state])
                {
                    Tag = device,
                    ForeColor = device.IsActive ? list.ForeColor : SystemColors.GrayText
                });
            }
            List<ListViewItem> active = [.. list.Items.Cast<ListViewItem>().Where(i => Device(i).IsActive)];
            ListViewItem? choice = active.Find(i => Device(i).Id == currentId)
                                ?? active.Find(i => Device(i).Id == savedId)
                                ?? active.Find(i => Device(i).DefaultRole.StartsWith("Default,") || Device(i).DefaultRole == "Default")
                                ?? active.FirstOrDefault();
            if (choice != null)
            {
                choice.Selected = true;
                choice.Focused = true;
                choice.EnsureVisible();
            }
            list.EndUpdate();
        }

        private static AudioDeviceDetails Device(ListViewItem item) => (AudioDeviceDetails)item.Tag!;

        private static AudioDeviceDetails? SelectedDevice(ListView list) =>
            list.SelectedItems.Count > 0 ? Device(list.SelectedItems[0]) : null;

        private void List_SelectedIndexChanged(object sender, EventArgs e) => UpdateOk();

        /// <summary>Devices that are unplugged or disabled are shown in grey, and cannot be used.</summary>
        private void UpdateOk()
        {
            lblInputs.Text = "Input: " + (SelectedDevice(lvwInputs)?.Name ?? "none chosen");
            lblOutputs.Text = "Output: " + (SelectedDevice(lvwOutputs)?.Name ?? "none chosen");
            btnOk.Enabled = SelectedDevice(lvwInputs) is { IsActive: true } && SelectedDevice(lvwOutputs) is { IsActive: true };
        }
    }
}
