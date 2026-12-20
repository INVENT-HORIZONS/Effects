// The queue between the input and output devices. The capture thread writes; the output thread reads through the effects.
// The two devices have separate clocks: if the queue runs dry, silence is played; if it grows too long, the oldest
// audio is dropped. Either may be heard as a small click, and both are counted.
using NAudio.Wave;

namespace Effects.Audio
{
    public sealed class LiveQueue : ISampleProvider
    {
        private const double GainRampSeconds = 0.02;

        private readonly object sync = new();
        private readonly int inChannels, outChannels, capacity, targetFrames, maxFrames;
        private readonly float[] ring;          // interleaved input frames
        private readonly IAudioEffect[] effects;
        private readonly float maxGainStep;
        private readonly float[] inputPeaks = new float[2], outputPeaks = new float[2];
        private long written, read;             // positions in frames
        private bool primed;                    // waits for targetFrames before playing, then runs until dry
        private float currentGain;
        private volatile float gain;
        private volatile int underruns, overruns;   // each is written by one thread only

        /// <param name="targetMs">Audio to collect before playing starts.</param>
        /// <param name="slackMs">How far beyond twice the target the queue may grow before audio is dropped.</param>
        /// <param name="effects">The effect chain, in processing order.</param>
        public LiveQueue(int sampleRate, int inChannels, int outChannels, double targetMs, double slackMs, IAudioEffect[] effects)
        {
            this.inChannels = inChannels;
            this.outChannels = outChannels;
            this.effects = effects;
            targetFrames = Math.Max(1, (int)(sampleRate * targetMs / 1000));
            maxFrames = targetFrames * 2 + (int)(sampleRate * slackMs / 1000);
            capacity = maxFrames + sampleRate;
            ring = new float[capacity * inChannels];
            maxGainStep = (float)(1.0 / (GainRampSeconds * sampleRate));
            WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, outChannels);
            foreach (IAudioEffect effect in effects)
            {
                effect.Prepare(sampleRate, outChannels);
            }
        }

        public WaveFormat WaveFormat { get; }

        /// <summary>Output level, 0..1. Starts at 0 so a microphone near the speakers cannot howl at switch-on.</summary>
        public float Gain
        {
            get => gain;
            set => gain = value;
        }

        public int Underruns => underruns;
        public int Overruns => overruns;

        public double QueuedMs
        {
            get
            {
                lock (sync)
                {
                    return (written - read) * 1000.0 / WaveFormat.SampleRate;
                }
            }
        }

        /// <summary>Highest input level since the last call, for channel 0 (left) or 1 (right).</summary>
        public float TakeInputPeak(int channel) => Interlocked.Exchange(ref inputPeaks[channel], 0f);

        /// <summary>Highest output level since the last call, after the volume control.</summary>
        public float TakeOutputPeak(int channel) => Interlocked.Exchange(ref outputPeaks[channel], 0f);

        public void Write(float[] interleaved, int sampleCount)
        {
            NotePeaks(inputPeaks, interleaved, 0, sampleCount / inChannels, inChannels);
            lock (sync)
            {
                for (int i = 0; i + inChannels <= sampleCount; i += inChannels, written++)
                {
                    Array.Copy(interleaved, i, ring, (int)(written % capacity) * inChannels, inChannels);
                }
                if (written - read > maxFrames)
                {
                    read = written - targetFrames;
                    overruns++;
                }
            }
        }

        public int Read(float[] buffer, int offset, int count)
        {
            ProAudioThread.Enter();
            int frames = count / outChannels;
            int taken = Take(buffer, offset, frames);
            Array.Clear(buffer, offset + taken * outChannels, (frames - taken) * outChannels);
            foreach (IAudioEffect effect in effects)
            {
                effect.Process(buffer, offset, frames, outChannels, WaveFormat.SampleRate);
            }
            ApplyGainAndLimit(buffer, offset, frames);
            NotePeaks(outputPeaks, buffer, offset, frames, outChannels);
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
                    underruns++;
                    primed = false;
                }
                return taken;
            }
        }

        /// <summary>
        /// Mono input goes to the first two outputs, and a mono output gets the average of the inputs.
        /// Otherwise channels map straight across and extra outputs are silent.
        /// </summary>
        private void MapFrame(int source, float[] buffer, int target)
        {
            if (outChannels == 1)
            {
                float sum = 0f;
                for (int c = 0; c < inChannels; c++)
                {
                    sum += ring[source + c];
                }
                buffer[target] = sum / inChannels;
                return;
            }
            for (int c = 0; c < outChannels; c++)
            {
                bool monoToBoth = inChannels == 1 && c < 2;
                buffer[target + c] = monoToBoth ? ring[source] : (c < inChannels ? ring[source + c] : 0f);
            }
        }

        private void ApplyGainAndLimit(float[] buffer, int offset, int frames)
        {
            float target = gain;
            for (int f = 0; f < frames; f++)
            {
                currentGain += Math.Clamp(target - currentGain, -maxGainStep, maxGainStep);
                for (int c = 0; c < outChannels; c++)
                {
                    int i = offset + f * outChannels + c;
                    buffer[i] = Math.Clamp(buffer[i] * currentGain, -1f, 1f);
                }
            }
        }

        private static void NotePeaks(float[] peaks, float[] samples, int offset, int frames, int channels)
        {
            for (int c = 0; c < 2; c++)
            {
                int source = Math.Min(c, channels - 1);     // mono shows on both bars
                float peak = 0f;
                for (int f = 0; f < frames; f++)
                {
                    peak = Math.Max(peak, Math.Abs(samples[offset + f * channels + source]));
                }
                if (peak > Volatile.Read(ref peaks[c]))
                {
                    Volatile.Write(ref peaks[c], peak);
                }
            }
        }
    }
}
