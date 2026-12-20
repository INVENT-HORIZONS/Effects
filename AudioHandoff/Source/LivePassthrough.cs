// Live audio path: captures from one Windows audio input, runs the sound through a chain of effects and plays
// it on an output. New code, not part of CardCapture; it uses the same capture and playback techniques.
// The input is captured at the OUTPUT's sample rate (Windows converts if the device runs at another rate),
// so the effects only ever deal with one rate. The two devices have separate clocks, so a short queue sits
// between them: if it runs dry, silence is played; if it grows too long, the oldest audio is dropped.
using System;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace LiveEffects
{
    /// <summary>Changes a block of interleaved samples in place. Runs on the audio thread: no allocation, locks, files or UI.</summary>
    public interface IAudioEffect
    {
        void Process(float[] buffer, int offset, int frames, int channels, int sampleRate);
    }

    /// <summary>The queue between the two devices. The capture thread writes; the output thread reads through the effects.</summary>
    public sealed class LiveQueue : ISampleProvider
    {
        private const double GainRampSeconds = 0.02;

        private readonly object sync = new object();
        private readonly int inChannels, outChannels, capacity, targetFrames, maxFrames;
        private readonly float[] ring;          // interleaved input frames
        private readonly float maxGainStep;
        private long written, read;             // positions in frames
        private bool primed;                    // waits for targetFrames before playing, then runs until dry
        private float currentGain;

        public LiveQueue(int sampleRate, int inChannels, int outChannels, double targetMs)
        {
            this.inChannels = inChannels;
            this.outChannels = outChannels;
            targetFrames = Math.Max(1, (int)(sampleRate * targetMs / 1000));
            maxFrames = targetFrames * 2 + sampleRate / 50;     // room for one late 10 ms batch each side
            capacity = maxFrames + sampleRate;
            ring = new float[capacity * inChannels];
            maxGainStep = (float)(1.0 / (GainRampSeconds * sampleRate));
            WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, outChannels);
        }

        public WaveFormat WaveFormat { get; }
        /// <summary>Output level, 0..1. Starts at 0 so a microphone near the speakers cannot howl at switch-on.</summary>
        public volatile float Gain;
        /// <summary>Replace the whole array to change the chain while playing (never modify it in place).</summary>
        public volatile IAudioEffect[] Effects = new IAudioEffect[0];
        public int Underruns { get; private set; }
        public int Overruns { get; private set; }
        public int QueuedFrames { get { lock (sync) { return (int)(written - read); } } }

        public void Write(float[] interleaved, int sampleCount)
        {
            lock (sync)
            {
                for (int i = 0; i + inChannels <= sampleCount; i += inChannels, written++)
                {
                    Array.Copy(interleaved, i, ring, (int)(written % capacity) * inChannels, inChannels);
                }
                if (written - read > maxFrames)
                {
                    read = written - targetFrames;
                    Overruns++;
                }
            }
        }

        public int Read(float[] buffer, int offset, int count)
        {
            int frames = count / outChannels;
            int taken = Take(buffer, offset, frames);
            Array.Clear(buffer, offset + taken * outChannels, (frames - taken) * outChannels);
            foreach (IAudioEffect effect in Effects)
            {
                effect.Process(buffer, offset, frames, outChannels, WaveFormat.SampleRate);
            }
            ApplyGainAndLimit(buffer, offset, frames);
            return frames * outChannels;    // always a full block: returning 0 would end playback
        }

        private int Take(float[] buffer, int offset, int frames)
        {
            lock (sync)
            {
                int queued = (int)(written - read);
                primed = primed || queued >= targetFrames;
                if (!primed)
                {
                    return 0;
                }
                int taken = Math.Min(frames, queued);
                for (int f = 0; f < taken; f++, read++)
                {
                    MapFrame((int)(read % capacity) * inChannels, buffer, offset + f * outChannels);
                }
                if (taken < frames)
                {
                    Underruns++;
                    primed = false;
                }
                return taken;
            }
        }

        /// <summary>Mono input goes to the first two outputs; otherwise channels map straight across, extras are silent.</summary>
        private void MapFrame(int source, float[] buffer, int target)
        {
            for (int c = 0; c < outChannels; c++)
            {
                bool monoToBoth = inChannels == 1 && c < 2;
                buffer[target + c] = monoToBoth ? ring[source] : (c < inChannels ? ring[source + c] : 0f);
            }
        }

        private void ApplyGainAndLimit(float[] buffer, int offset, int frames)
        {
            float target = Gain;
            for (int f = 0; f < frames; f++)
            {
                currentGain += Math.Max(-maxGainStep, Math.Min(maxGainStep, target - currentGain));
                for (int c = 0; c < outChannels; c++)
                {
                    int i = offset + f * outChannels + c;
                    buffer[i] = Math.Max(-1f, Math.Min(1f, buffer[i] * currentGain));
                }
            }
        }
    }

    /// <summary>Opens the two devices and joins them with a <see cref="LiveQueue"/>.</summary>
    public sealed class LivePassthrough : IDisposable
    {
        private readonly MMDevice input, output;
        private readonly WasapiCapture capture;
        private readonly WasapiOut player;

        /// <summary>Raised on an audio thread if either device stops, e.g. it was unplugged: BeginInvoke to the UI.</summary>
        public event EventHandler<StoppedEventArgs> Stopped;

        public LivePassthrough(string inputId, string outputId, int bufferMs = 20, double queueMs = 10)
        {
            try
            {
                using (var enumerator = new MMDeviceEnumerator())
                {
                    input = enumerator.GetDevice(inputId);
                    output = enumerator.GetDevice(outputId);
                }
                WaveFormat outMix = output.AudioClient.MixFormat;
                capture = new WasapiCapture(input, true, bufferMs);
                int inChannels = capture.WaveFormat.Channels;
                capture.WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(outMix.SampleRate, inChannels);
                Queue = new LiveQueue(outMix.SampleRate, inChannels, outMix.Channels, queueMs);
                float[] scratch = new float[outMix.SampleRate * inChannels];
                capture.DataAvailable += (s, e) =>
                {
                    Buffer.BlockCopy(e.Buffer, 0, scratch, 0, e.BytesRecorded);     // already 32-bit float
                    Queue.Write(scratch, e.BytesRecorded / sizeof(float));
                };
                capture.RecordingStopped += (s, e) => Stopped?.Invoke(this, e);
                player = new WasapiOut(output, AudioClientShareMode.Shared, true, bufferMs);
                player.PlaybackStopped += (s, e) => Stopped?.Invoke(this, e);
                player.Init(new NAudio.Wave.SampleProviders.SampleToWaveProvider(Queue));
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public LiveQueue Queue { get; }

        public void Start()
        {
            capture.StartRecording();
            player.Play();
        }

        public void Dispose()
        {
            Stopped = null;
            player?.Dispose();
            capture?.Dispose();
            input?.Dispose();
            output?.Dispose();
        }
    }
}
