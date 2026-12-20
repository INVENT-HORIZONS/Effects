// Discovers the PC's audio input and output devices at runtime using Windows Core Audio (via NAudio),
// and raises an event when devices are plugged in, removed, enabled or disabled.
using System;
using System.Collections.Generic;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;
using NAudio.Wave;

namespace CardCapture
{
    public enum DeviceKind
    {
        Input,
        Output
    }

    /// <summary>One audio input or output device, as reported by Windows on this PC.</summary>
    public class AudioDeviceInfo
    {
        /// <summary>Windows endpoint ID; stays the same across restarts, so it is safe to save in settings.</summary>
        public string Id { get; set; }
        public string Name { get; set; }
        public DeviceKind Kind { get; set; }
        /// <summary>Connection type, e.g. "Microphone", "Line In", "Speakers", "Headphones".</summary>
        public string ConnectionType { get; set; }
        /// <summary>Channel count of the Windows mix format, or 0 if it could not be read.</summary>
        public int Channels { get; set; }
        /// <summary>Sample rate of the Windows mix format in Hz, or 0 if it could not be read.</summary>
        public int SampleRate { get; set; }
    }

    /// <summary>Everything Windows reports about one audio endpoint, for the All Devices information dialog.</summary>
    public class AudioDeviceDetails
    {
        public string Id { get; set; }
        public DeviceKind Kind { get; set; }
        public string Name { get; set; }
        /// <summary>The hardware the endpoint belongs to, e.g. "USB Audio Device" or "NVIDIA High Definition Audio".</summary>
        public string Adapter { get; set; }
        /// <summary>How that hardware is attached, e.g. "USB" or "HD Audio" (blank if Windows does not say).</summary>
        public string Connection { get; set; }
        public string ConnectionType { get; set; }
        /// <summary>"Active", "Unplugged", "Disabled" or "Not present".</summary>
        public string State { get; set; }
        public bool IsActive { get; set; }
        /// <summary>"Default", "Default for calls", both, or blank.</summary>
        public string DefaultRole { get; set; }
        /// <summary>Shared-mode (mix) format; 0 when the device is not active.</summary>
        public int Channels { get; set; }
        public int SampleRate { get; set; }
        /// <summary>e.g. "32-bit float": the format Windows mixes in for this device (blank when not active).</summary>
        public string MixFormat { get; set; }
        /// <summary>e.g. "24-bit, 48,000 Hz, 2 ch": the format the hardware itself is set to (blank if unknown).</summary>
        public string HardwareFormat { get; set; }
        /// <summary>Volume 0..100, or -1 when not available.</summary>
        public int VolumePercent { get; set; } = -1;
        public bool Muted { get; set; }
    }

    public static class AudioDevices
    {
        // Property keys NAudio does not name: where the device is attached, and its hardware format
        private static readonly PropertyKey EnumeratorNameKey = new PropertyKey(new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), 24);
        private static readonly PropertyKey DeviceFormatKey = new PropertyKey(new Guid("f19f064d-082c-4e27-bc73-6882a1bb8e4c"), 0);

        private static MMDeviceEnumerator watchEnumerator;
        private static DeviceChangeListener listener;

        /// <summary>
        /// Raised when a device is added, removed, enabled or disabled.
        /// Fires on a background thread: handlers must BeginInvoke onto the UI thread.
        /// </summary>
        public static event EventHandler DevicesChanged;

        public static int Count(DeviceKind kind)
        {
            using (var enumerator = new MMDeviceEnumerator())
            {
                return enumerator.EnumerateAudioEndPoints(ToDataFlow(kind), DeviceState.Active).Count;
            }
        }

        public static List<AudioDeviceInfo> GetDevices(DeviceKind kind)
        {
            var devices = new List<AudioDeviceInfo>();
            using (var enumerator = new MMDeviceEnumerator())
            {
                foreach (MMDevice device in enumerator.EnumerateAudioEndPoints(ToDataFlow(kind), DeviceState.Active))
                {
                    using (device)
                    {
                        devices.Add(ReadDeviceInfo(device, kind));
                    }
                }
            }
            devices.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
            return devices;
        }

        /// <summary>
        /// The output Windows sends ordinary sound to (its "default device": the active speakers), or null if
        /// there is none. Read fresh each time, because the user can change it at any moment.
        /// </summary>
        public static AudioDeviceInfo GetDefaultOutput()
        {
            using (var enumerator = new MMDeviceEnumerator())
            {
                if (!enumerator.HasDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia))
                {
                    return null;
                }
                using (MMDevice device = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia))
                {
                    return ReadDeviceInfo(device, DeviceKind.Output);
                }
            }
        }

        /// <summary>
        /// Every audio endpoint Windows knows about, inputs and outputs, with as much detail as it reports.
        /// Active, unplugged and disabled devices are always included; devices that are no longer present
        /// (ones Windows merely remembers) only if asked for. Sorted: inputs then outputs, active first, by name.
        /// </summary>
        public static List<AudioDeviceDetails> GetAllDeviceDetails(bool includeNotPresent)
        {
            var result = new List<AudioDeviceDetails>();
            DeviceState states = DeviceState.Active | DeviceState.Unplugged | DeviceState.Disabled;
            if (includeNotPresent)
            {
                states |= DeviceState.NotPresent;
            }
            using (var enumerator = new MMDeviceEnumerator())
            {
                var defaults = new Dictionary<string, string>();
                NoteDefault(enumerator, defaults, DataFlow.Render, Role.Multimedia, "Default");
                NoteDefault(enumerator, defaults, DataFlow.Render, Role.Communications, "Default for calls");
                NoteDefault(enumerator, defaults, DataFlow.Capture, Role.Multimedia, "Default");
                NoteDefault(enumerator, defaults, DataFlow.Capture, Role.Communications, "Default for calls");
                foreach (MMDevice device in enumerator.EnumerateAudioEndPoints(DataFlow.All, states))
                {
                    using (device)
                    {
                        AudioDeviceDetails details = ReadDetails(device);
                        string role;
                        details.DefaultRole = defaults.TryGetValue(details.Id, out role) ? role : "";
                        result.Add(details);
                    }
                }
            }
            result.Sort(CompareDetails);
            return result;
        }

        private static int CompareDetails(AudioDeviceDetails a, AudioDeviceDetails b)
        {
            if (a.Kind != b.Kind)
            {
                return a.Kind == DeviceKind.Input ? -1 : 1;
            }
            if (a.IsActive != b.IsActive)
            {
                return a.IsActive ? -1 : 1;
            }
            return string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>Records which device is a Windows default for a direction and role (a device can hold several).</summary>
        private static void NoteDefault(MMDeviceEnumerator enumerator, Dictionary<string, string> defaults, DataFlow flow, Role role, string label)
        {
            if (!enumerator.HasDefaultAudioEndpoint(flow, role))
            {
                return;
            }
            using (MMDevice device = enumerator.GetDefaultAudioEndpoint(flow, role))
            {
                string existing;
                defaults[device.ID] = defaults.TryGetValue(device.ID, out existing) ? existing + ", " + label.ToLower() : label;
            }
        }

        private static AudioDeviceDetails ReadDetails(MMDevice device)
        {
            DeviceKind kind = device.DataFlow == DataFlow.Capture ? DeviceKind.Input : DeviceKind.Output;
            var details = new AudioDeviceDetails
            {
                Id = device.ID,
                Kind = kind,
                Name = ReadText(() => device.FriendlyName),
                Adapter = ReadText(() => device.DeviceFriendlyName),
                Connection = DescribeConnection(ReadText(() => device.Properties.Contains(EnumeratorNameKey) ? device.Properties[EnumeratorNameKey].Value as string : "")),
                ConnectionType = ReadConnectionType(device, kind),
                State = DescribeState(device.State),
                IsActive = device.State == DeviceState.Active,
                HardwareFormat = ReadHardwareFormat(device)
            };
            if (details.IsActive)
            {
                ReadLiveDetails(device, details);
            }
            return details;
        }

        /// <summary>Mix format, volume and mute: only an active device can be asked for these.</summary>
        private static void ReadLiveDetails(MMDevice device, AudioDeviceDetails details)
        {
            try
            {
                WaveFormat format = device.AudioClient.MixFormat;
                details.Channels = format.Channels;
                details.SampleRate = format.SampleRate;
                bool isFloat = format.Encoding == WaveFormatEncoding.IeeeFloat ||
                               (format is WaveFormatExtensible && ((WaveFormatExtensible)format).SubFormat == NAudio.Dmo.AudioMediaSubtypes.MEDIASUBTYPE_IEEE_FLOAT);
                details.MixFormat = $"{format.BitsPerSample}-bit {(isFloat ? "float" : "PCM")}";
            }
            catch (Exception)
            {
                // In exclusive use by another program, or refused by the driver: leave as unknown
            }
            try
            {
                details.VolumePercent = (int)Math.Round(device.AudioEndpointVolume.MasterVolumeLevelScalar * 100);
                details.Muted = device.AudioEndpointVolume.Mute;
            }
            catch (Exception)
            {
                // Some endpoints have no volume control
            }
        }

        /// <summary>
        /// The format the hardware itself is configured for (set in Windows Sound settings, Advanced tab), read
        /// from the WAVEFORMATEX blob Windows stores for the endpoint; blank if it is not there.
        /// </summary>
        private static string ReadHardwareFormat(MMDevice device)
        {
            try
            {
                if (!device.Properties.Contains(DeviceFormatKey))
                {
                    return "";
                }
                var blob = device.Properties[DeviceFormatKey].Value as byte[];
                if (blob == null || blob.Length < 16)
                {
                    return "";
                }
                int channels = BitConverter.ToUInt16(blob, 2);
                int rate = BitConverter.ToInt32(blob, 4);
                int bits = BitConverter.ToUInt16(blob, 14);
                if (blob.Length >= 20 && BitConverter.ToUInt16(blob, 16) >= 2)
                {
                    int validBits = BitConverter.ToUInt16(blob, 18);   // e.g. 24 valid bits carried in a 32-bit container
                    bits = validBits > 0 ? validBits : bits;
                }
                return $"{bits}-bit, {rate:N0} Hz, {channels} ch";
            }
            catch (Exception)
            {
                return "";
            }
        }

        private static string ReadText(Func<string> read)
        {
            try
            {
                return read() ?? "";
            }
            catch (Exception)
            {
                return "";
            }
        }

        private static string DescribeState(DeviceState state)
        {
            switch (state)
            {
                case DeviceState.Active: return "Active";
                case DeviceState.Unplugged: return "Unplugged";
                case DeviceState.Disabled: return "Disabled";
                default: return "Not present";
            }
        }

        /// <summary>Turns Windows' bus name for the hardware ("USB", "HDAUDIO", "BTHENUM", ...) into plain words.</summary>
        private static string DescribeConnection(string enumeratorName)
        {
            switch ((enumeratorName ?? "").ToUpperInvariant())
            {
                case "USB": return "USB";
                case "HDAUDIO": return "HD Audio";
                case "BTHENUM":
                case "BTHHFENUM": return "Bluetooth";
                case "": return "";
                default: return enumeratorName;
            }
        }

        /// <summary>Opens a device by its endpoint ID. The caller must dispose the result.</summary>
        public static MMDevice OpenDevice(string id)
        {
            using (var enumerator = new MMDeviceEnumerator())
            {
                return enumerator.GetDevice(id);
            }
        }

        /// <summary>"Mono", "Stereo", "6 channels", or "Unknown" for 0.</summary>
        public static string DescribeChannels(int channels)
        {
            switch (channels)
            {
                case 0: return "Unknown";
                case 1: return "Mono";
                case 2: return "Stereo";
                default: return channels + " channels";
            }
        }

        /// <summary>Starts listening for device changes. Call once at startup.</summary>
        public static void StartWatching()
        {
            if (watchEnumerator != null)
            {
                return;
            }
            watchEnumerator = new MMDeviceEnumerator();
            listener = new DeviceChangeListener();
            watchEnumerator.RegisterEndpointNotificationCallback(listener);
        }

        /// <summary>Stops listening for device changes. Call once at shutdown.</summary>
        public static void StopWatching()
        {
            if (watchEnumerator == null)
            {
                return;
            }
            watchEnumerator.UnregisterEndpointNotificationCallback(listener);
            watchEnumerator.Dispose();
            watchEnumerator = null;
            listener = null;
        }

        private static AudioDeviceInfo ReadDeviceInfo(MMDevice device, DeviceKind kind)
        {
            var info = new AudioDeviceInfo
            {
                Id = device.ID,
                Name = device.FriendlyName,
                Kind = kind,
                ConnectionType = ReadConnectionType(device, kind)
            };
            ReadMixFormat(device, info);
            return info;
        }

        private static void ReadMixFormat(MMDevice device, AudioDeviceInfo info)
        {
            try
            {
                var format = device.AudioClient.MixFormat;
                info.Channels = format.Channels;
                info.SampleRate = format.SampleRate;
            }
            catch (Exception)
            {
                // Some drivers refuse to open while in exclusive use; leave the values as "unknown".
            }
        }

        private static string ReadConnectionType(MMDevice device, DeviceKind kind)
        {
            try
            {
                var key = PropertyKeys.PKEY_AudioEndpoint_FormFactor;
                if (device.Properties.Contains(key))
                {
                    return DescribeFormFactor(Convert.ToInt32(device.Properties[key].Value), kind);
                }
            }
            catch (Exception)
            {
                // Property store unavailable; fall through to "Unknown".
            }
            return "Unknown";
        }

        /// <summary>Maps the Windows EndpointFormFactor enum to a readable name.</summary>
        private static string DescribeFormFactor(int formFactor, DeviceKind kind)
        {
            switch (formFactor)
            {
                case 0: return "Network";
                case 1: return "Speakers";
                case 2: return kind == DeviceKind.Input ? "Line In" : "Line Out";
                case 3: return "Headphones";
                case 4: return "Microphone";
                case 5: return "Headset";
                case 6: return "Handset";
                case 7: return "Digital";
                case 8: return "S/PDIF";
                case 9: return "HDMI / Display";
                default: return "Unknown";
            }
        }

        private static DataFlow ToDataFlow(DeviceKind kind)
        {
            return kind == DeviceKind.Input ? DataFlow.Capture : DataFlow.Render;
        }

        private static void RaiseDevicesChanged()
        {
            DevicesChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>Receives Windows device notifications; must return quickly and never block.</summary>
        private class DeviceChangeListener : IMMNotificationClient
        {
            public void OnDeviceStateChanged(string deviceId, DeviceState newState) { RaiseDevicesChanged(); }
            public void OnDeviceAdded(string pwstrDeviceId) { RaiseDevicesChanged(); }
            public void OnDeviceRemoved(string deviceId) { RaiseDevicesChanged(); }
            public void OnDefaultDeviceChanged(DataFlow flow, Role role, string defaultDeviceId) { }
            public void OnPropertyValueChanged(string pwstrDeviceId, PropertyKey key) { }
        }
    }
}
