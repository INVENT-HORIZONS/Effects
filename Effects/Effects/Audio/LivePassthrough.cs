// Live audio path: captures from one Windows audio input, runs the sound through the effects and plays it on an output.
// In shared mode the input is captured at the OUTPUT's sample rate (Windows converts if the device runs at another
// rate); in exclusive mode both devices are opened at a rate they share. Either way the effects deal with one rate.
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Effects.Audio
{
    /// <summary>Opens the two devices and joins them with a <see cref="LiveQueue"/>.</summary>
    public sealed class LivePassthrough : IDisposable
    {
        private const int SharedPeriodMs = 10;      // how often Windows hands over audio in shared mode
        private const int SharedOutputMs = 22;      // shortest output buffer Windows gave in shared mode when measured

        private readonly MMDevice input, output;
        private readonly int capturePeriodMs, outputBufferMs;
        private IWaveIn? capture;
        private WasapiOut? player;

        /// <summary>Raised if either device stops, e.g. it was unplugged. May be on an audio thread: BeginInvoke to the UI.</summary>
        public event EventHandler<StoppedEventArgs>? Stopped;

        public LivePassthrough(string inputId, string outputId, int bufferMs, bool exclusive, IAudioEffect[] effects)
        {
            input = AudioDevices.OpenDevice(inputId);
            output = AudioDevices.OpenDevice(outputId);
            try
            {
                if (exclusive)
                {
                    bufferMs = Math.Max(ExclusiveMode.ClampBufferMs(input, bufferMs), ExclusiveMode.ClampBufferMs(output, bufferMs));
                    capturePeriodMs = bufferMs;
                    Queue = OpenExclusive(bufferMs, effects);
                }
                else
                {
                    capturePeriodMs = SharedPeriodMs;
                    Queue = OpenShared(bufferMs, effects);
                }
                outputBufferMs = exclusive ? bufferMs : Math.Max(bufferMs, SharedOutputMs);
                ConnectCapture(capture!);
                player!.PlaybackStopped += (s, e) => Stopped?.Invoke(this, e);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public LiveQueue Queue { get; }

        /// <summary>Rough time from input to output in milliseconds, not counting the hardware's own delay.</summary>
        public double EstimatedDelayMs => capturePeriodMs + Queue.QueuedMs + outputBufferMs;

        private LiveQueue OpenShared(int bufferMs, IAudioEffect[] effects)
        {
            WaveFormat outMix;
            using (AudioClient client = output.AudioClient)
            {
                outMix = client.MixFormat;
            }
            var shared = new WasapiCapture(input, true, bufferMs);
            capture = shared;
            int inChannels = shared.WaveFormat.Channels;
            shared.WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(outMix.SampleRate, inChannels);
            var queue = new LiveQueue(outMix.SampleRate, inChannels, outMix.Channels, Math.Max(5, bufferMs / 2.0), 2 * SharedPeriodMs, effects);
            player = new WasapiOut(output, AudioClientShareMode.Shared, true, bufferMs);
            player.Init(new SampleToWaveProvider(queue));
            return queue;
        }

        private LiveQueue OpenExclusive(int bufferMs, IAudioEffect[] effects)
        {
            (WaveFormat inFormat, WaveFormat outFormat) = ExclusiveMode.FindFormats(input, output);
            capture = new ExclusiveCapture(input, inFormat, bufferMs);
            var queue = new LiveQueue(outFormat.SampleRate, inFormat.Channels, outFormat.Channels, bufferMs, bufferMs, effects);
            player = new WasapiOut(output, AudioClientShareMode.Exclusive, true, bufferMs);
            player.Init(new DeviceFormatProvider(queue, outFormat));
            return queue;
        }

        private void ConnectCapture(IWaveIn source)
        {
            var converter = new SampleConverter(source.WaveFormat);
            float[] scratch = new float[source.WaveFormat.SampleRate * source.WaveFormat.Channels];
            source.DataAvailable += (s, e) =>
            {
                int count = converter.Convert(e.Buffer, e.BytesRecorded, ref scratch);
                Queue.Write(scratch, count);
            };
            source.RecordingStopped += (s, e) => Stopped?.Invoke(this, e);
        }

        public void Start()
        {
            capture!.StartRecording();
            player!.Play();
        }

        public void Dispose()
        {
            Stopped = null;
            player?.Dispose();
            capture?.Dispose();
            input.Dispose();
            output.Dispose();
        }
    }
}
