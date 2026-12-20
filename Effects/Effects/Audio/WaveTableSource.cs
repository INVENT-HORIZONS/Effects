#nullable disable
// Continuous waveform generator that plays precomputed wave tables in a loop. Every channel is independent:
// its own waveform, frequency, level and phase inversion, with its own table and its own play position.
// All of these can be changed while playing: a new table takes over at the same point in the cycle, and
// level changes glide over ~20 ms, so nothing clicks.
// Each table holds the smallest whole number of cycles that fits an exact number of samples,
// so the loop is seamless and the frequency is exact at any sample rate
// (e.g. 1 kHz = 48 samples / 1 cycle at 48 kHz, or 441 samples / 10 cycles at 44.1 kHz).
// A channel can also sweep its frequency. A table is one fixed frequency, so while sweeping the channel
// is computed sample by sample from a running phase instead, and hands back to its table when the sweep ends.
using System;
using System.Threading;
using NAudio.Wave;

namespace Effects.Audio
{
    public enum Waveform
    {
        Sine,
        Triangle,
        Square,
        RisingSawtooth,
        FallingSawtooth
    }

    public class WaveTableSource : ISampleProvider
    {
        /// <summary>How long a level change takes to glide from full scale to silence (shorter changes take less).</summary>
        private const double GainRampSeconds = 0.02;

        /// <summary>
        /// One channel's full-scale table (peak 1.0, already phase-inverted if chosen). Never modified after
        /// creation; any change builds a new one and swaps it in with a single reference write, so the audio
        /// thread never sees a half-made table.
        /// </summary>
        private sealed class ChannelTable
        {
            public float[] Samples;
            public int Cycles;
            public int FrequencyHz;
        }

        /// <summary>A repeating frequency sweep from the channel's own frequency to <see cref="EndHz"/>. Never modified after creation.</summary>
        private sealed class Sweep
        {
            public int EndHz;
            public double Seconds;
            public double StartProgress;   // 0..1: where in the sweep to begin (used to line a second generator up with the first)
            public bool Reverse;           // each pass runs from EndHz back to the channel's own frequency
        }

        private readonly Sweep[] latestSweep;        // sweep per channel (null = not sweeping), written by the UI thread
        private readonly Sweep[] playingSweep;       // sweep per channel the audio thread is running (audio thread only)
        private readonly double[] sweepPhase;        // running phase 0..1 of a sweeping channel, before its phase offset
        private readonly double[] sweepSamples;      // samples into the current pass of the sweep
        private readonly float[] sweepNowHz;         // the frequency a sweeping channel is at, for display

        private readonly ChannelTable[] latest;      // newest table per channel, written by the UI thread
        private readonly ChannelTable[] playing;     // table per channel the audio thread is reading (audio thread only)
        private readonly int[] position;             // play position per channel (audio thread only)
        private readonly float[] targetGain;         // written by the UI thread
        private readonly float[] currentGain;        // only touched by the audio thread once playing
        private readonly float maxGainStep;
        private readonly int sampleRate;

        /// <param name="channelWaveforms">The waveform for each output channel; its length sets the channel count.</param>
        /// <param name="channelFrequencies">Frequency of each channel in Hz.</param>
        /// <param name="channelAmplitudes">Peak level of each channel, 0..1 (e.g. 0.25 = -12 dBFS).</param>
        /// <param name="channelInverted">Optional per-channel phase inversion (true = upside down); null means none inverted.</param>
        public WaveTableSource(int sampleRate, Waveform[] channelWaveforms, int[] channelFrequencies, float[] channelAmplitudes,
                               bool[] channelInverted = null)
        {
            this.sampleRate = sampleRate;
            int channels = channelWaveforms.Length;
            ChannelWaveforms = (Waveform[])channelWaveforms.Clone();
            ChannelInverted = channelInverted != null ? (bool[])channelInverted.Clone() : new bool[channels];
            ChannelPhaseDegrees = new double[channels];
            targetGain = (float[])channelAmplitudes.Clone();
            currentGain = (float[])channelAmplitudes.Clone();
            maxGainStep = (float)(1.0 / (GainRampSeconds * sampleRate));
            latest = new ChannelTable[channels];
            playing = new ChannelTable[channels];
            position = new int[channels];
            latestSweep = new Sweep[channels];
            playingSweep = new Sweep[channels];
            sweepPhase = new double[channels];
            sweepSamples = new double[channels];
            sweepNowHz = new float[channels];
            for (int c = 0; c < channels; c++)
            {
                CheckFrequency(channelFrequencies[c]);
                latest[c] = BuildChannelTable(c, channelFrequencies[c]);
            }
            WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, channels);
        }

        /// <summary>Convenience overload: every channel at the same frequency and peak level.</summary>
        public WaveTableSource(int sampleRate, Waveform[] channelWaveforms, int frequencyHz, float amplitude,
                               bool[] channelInverted = null)
            : this(sampleRate, channelWaveforms, Filled(channelWaveforms.Length, frequencyHz),
                   Filled(channelWaveforms.Length, amplitude), channelInverted)
        {
        }

        public WaveFormat WaveFormat { get; }
        public Waveform[] ChannelWaveforms { get; }
        public bool[] ChannelInverted { get; }

        /// <summary>Phase offset of each channel in degrees; positive = the channel leads (its cycle starts earlier).</summary>
        public double[] ChannelPhaseDegrees { get; }

        /// <summary>
        /// When true, channels running at the same frequency as the first channel play in lock-step with it,
        /// so their phase offsets (<see cref="SetPhase"/>) give an exact, fixed phase difference.
        /// </summary>
        public volatile bool PositionsLinked;

        /// <summary>Sets one channel's phase offset in degrees (positive = leads), even while playing.</summary>
        public void SetPhase(int channel, double degrees)
        {
            ChannelPhaseDegrees[channel] = degrees;
            Replace(channel, Current(channel).FrequencyHz);
        }

        public int GetFrequency(int channel) => Current(channel).FrequencyHz;
        public int GetCycles(int channel) => Current(channel).Cycles;
        public int GetTableLength(int channel) => Current(channel).Samples.Length;

        /// <summary>
        /// Makes one channel sweep, over and over, from its own frequency to <paramref name="endHz"/> in
        /// <paramref name="seconds"/>. The sweep is logarithmic (each octave takes the same time) and may go
        /// up or down. Works while playing; the waveform stays continuous.
        /// </summary>
        /// <param name="startProgress">Where in the sweep to begin, 0..1; only applies when the channel was not already sweeping.</param>
        /// <param name="reverse">True to run each pass the other way: from <paramref name="endHz"/> to the channel's own frequency.</param>
        public void SetSweep(int channel, int endHz, double seconds, double startProgress = 0, bool reverse = false)
        {
            CheckFrequency(endHz);
            var sweep = new Sweep
            {
                EndHz = endHz,
                Seconds = Math.Max(0.001, seconds),
                StartProgress = Math.Max(0, Math.Min(1, startProgress)),
                Reverse = reverse
            };
            Volatile.Write(ref latestSweep[channel], sweep);
        }

        /// <summary>Stops one channel sweeping; it carries on at its own frequency from the same point in the cycle.</summary>
        public void ClearSweep(int channel)
        {
            Volatile.Write(ref latestSweep[channel], null);
        }

        public bool IsSweeping(int channel) => Volatile.Read(ref latestSweep[channel]) != null;

        /// <summary>The frequency a sweeping channel has reached (0 if it has not started playing yet).</summary>
        public float GetSweepFrequency(int channel) => sweepNowHz[channel];

        /// <summary>How far through the current pass a sweeping channel is, 0..1 (0 if it is not sweeping).</summary>
        public double GetSweepProgress(int channel)
        {
            Sweep sweep = playingSweep[channel];
            return sweep == null ? 0 : Math.Max(0, Math.Min(1, sweepSamples[channel] / (sweep.Seconds * sampleRate)));
        }

        /// <summary>The level each channel is set to (peak, 0..1).</summary>
        public float GetAmplitude(int channel)
        {
            return targetGain[channel];
        }

        /// <summary>A copy of one channel's wave table at its set level (what that channel plays).</summary>
        public float[] GetTable(int channel)
        {
            float[] table = Current(channel).Samples;
            var result = new float[table.Length];
            for (int i = 0; i < table.Length; i++)
            {
                result[i] = table[i] * targetGain[channel];
            }
            return result;
        }

        /// <summary>
        /// Changes one channel's frequency, even while playing. The audio thread picks up the new table at
        /// the same point in the cycle, so the waveform continues smoothly at the new pitch.
        /// </summary>
        public void SetFrequency(int channel, int frequencyHz)
        {
            CheckFrequency(frequencyHz);
            Replace(channel, frequencyHz);
        }

        /// <summary>
        /// Sets everything that shapes one channel's table (waveform, frequency, inversion, phase offset) in one
        /// go, building the table once. Works while playing; the level is set separately with SetAmplitude.
        /// </summary>
        public void SetChannel(int channel, Waveform waveform, int frequencyHz, bool inverted, double phaseDegrees)
        {
            CheckFrequency(frequencyHz);
            ChannelWaveforms[channel] = waveform;
            ChannelInverted[channel] = inverted;
            ChannelPhaseDegrees[channel] = phaseDegrees;
            Replace(channel, frequencyHz);
        }

        /// <summary>Changes one channel's waveform, even while playing, at the same point in the cycle (no phase jump).</summary>
        public void SetWaveform(int channel, Waveform waveform)
        {
            ChannelWaveforms[channel] = waveform;
            Replace(channel, Current(channel).FrequencyHz);
        }

        /// <summary>Flips one channel's waveform upside down (or back), even while playing, with no phase jump.</summary>
        public void SetInverted(int channel, bool inverted)
        {
            ChannelInverted[channel] = inverted;
            Replace(channel, Current(channel).FrequencyHz);
        }

        /// <summary>Sets one channel's peak level (0..1). While playing, the level glides there over up to ~20 ms.</summary>
        public void SetAmplitude(int channel, float amplitude)
        {
            targetGain[channel] = Math.Max(0f, Math.Min(1f, amplitude));
        }

        private ChannelTable Current(int channel)
        {
            return Volatile.Read(ref latest[channel]);
        }

        private void Replace(int channel, int frequencyHz)
        {
            Volatile.Write(ref latest[channel], BuildChannelTable(channel, frequencyHz));
        }

        private void CheckFrequency(int frequencyHz)
        {
            if (frequencyHz <= 0 || frequencyHz >= sampleRate / 2)
            {
                throw new ArgumentOutOfRangeException(nameof(frequencyHz), "Frequency must be between 0 and half the sample rate.");
            }
        }

        private ChannelTable BuildChannelTable(int channel, int frequencyHz)
        {
            float peak = ChannelInverted[channel] ? -1f : 1f;
            double offsetCycles = ChannelPhaseDegrees[channel] / 360.0;
            float[] samples = BuildTable(ChannelWaveforms[channel], sampleRate, frequencyHz, peak, out int cycles, offsetCycles);
            return new ChannelTable { Samples = samples, Cycles = cycles, FrequencyHz = frequencyHz };
        }

        /// <summary>
        /// Fills the buffer with interleaved samples. Each channel plays at its own level, reading its own table
        /// at its own position, or, while sweeping, computed from its running phase.
        /// </summary>
        public int Read(float[] buffer, int offset, int count)
        {
            int channels = latest.Length;
            for (int c = 0; c < channels; c++)
            {
                TakeLatestTable(c);
                TakeLatestSweep(c);
            }
            if (PositionsLinked)
            {
                LockPositionsToFirstChannel();
            }
            int frames = count / channels;
            for (int f = 0; f < frames; f++)
            {
                for (int c = 0; c < channels; c++)
                {
                    float sample;
                    if (playingSweep[c] != null)
                    {
                        sample = NextSweepSample(c);
                    }
                    else
                    {
                        float[] table = playing[c].Samples;
                        sample = table[position[c]];
                        position[c] = (position[c] + 1) % table.Length;
                    }
                    buffer[offset++] = sample * NextGain(c);
                }
            }
            return frames * channels;
        }

        /// <summary>
        /// Starts, stops or updates one channel's sweep to match what was last asked for, keeping the waveform
        /// continuous: a starting sweep takes over from the table's current point in the cycle, and a stopping
        /// one hands that point back to the table.
        /// </summary>
        private void TakeLatestSweep(int channel)
        {
            Sweep newest = Volatile.Read(ref latestSweep[channel]);
            Sweep old = playingSweep[channel];
            if (newest == old)
            {
                return;
            }
            ChannelTable table = playing[channel];
            int length = table.Samples.Length;
            if (old == null)
            {
                sweepPhase[channel] = (double)((long)table.Cycles * position[channel] % length) / length;
                sweepSamples[channel] = newest.StartProgress * newest.Seconds * sampleRate;
            }
            else if (newest == null)
            {
                position[channel] = (int)Math.Round(sweepPhase[channel] * length / table.Cycles) % length;
                sweepNowHz[channel] = 0;
            }
            else
            {
                // New end frequency or time while sweeping: carry on from the same fraction of the way through
                sweepSamples[channel] = sweepSamples[channel] / (old.Seconds * sampleRate) * (newest.Seconds * sampleRate);
            }
            playingSweep[channel] = newest;
        }

        /// <summary>One sample of a sweeping channel: the waveform at its running phase, which then advances by the current frequency.</summary>
        private float NextSweepSample(int channel)
        {
            Sweep sweep = playingSweep[channel];
            double startHz = playing[channel].FrequencyHz;
            double total = sweep.Seconds * sampleRate;
            double fraction = sweepSamples[channel] / total;   // how far through this pass, in time
            double hz = startHz * Math.Pow(sweep.EndHz / startHz, sweep.Reverse ? 1 - fraction : fraction);
            sweepNowHz[channel] = (float)hz;

            double phase = sweepPhase[channel] + ChannelPhaseDegrees[channel] / 360.0;
            phase -= Math.Floor(phase);
            double value = Shape(ChannelWaveforms[channel], phase);

            sweepPhase[channel] += hz / sampleRate;
            if (sweepPhase[channel] >= 1.0)
            {
                sweepPhase[channel] -= 1.0;
            }
            if (++sweepSamples[channel] >= total)
            {
                sweepSamples[channel] = 0;   // end of this pass: start the next
            }
            return (float)(ChannelInverted[channel] ? -value : value);
        }

        /// <summary>
        /// Makes every channel that has the same table length as the first read from the same position, so their
        /// relative phase is exactly what their tables' phase offsets say (and stays that way).
        /// </summary>
        private void LockPositionsToFirstChannel()
        {
            int length = playing[0].Samples.Length;
            for (int c = 1; c < playing.Length; c++)
            {
                if (playing[c].Samples.Length == length)
                {
                    position[c] = position[0];
                }
                // Linked channels sweep together too: same phase and same place in the sweep as the first channel
                if (playingSweep[0] != null && playingSweep[c] != null)
                {
                    sweepPhase[c] = sweepPhase[0];
                    sweepSamples[c] = sweepSamples[0];
                }
            }
        }

        /// <summary>Switches one channel to its newest table, keeping the same point in the cycle.</summary>
        private void TakeLatestTable(int channel)
        {
            ChannelTable newest = Volatile.Read(ref latest[channel]);
            ChannelTable old = playing[channel];
            if (old != null && newest != old && newest.Samples.Length != old.Samples.Length)
            {
                position[channel] = MapPosition(position[channel], old, newest);
            }
            playing[channel] = newest;
        }

        /// <summary>
        /// Converts a table index to the index at the same phase (0..1 within the cycle) in another table.
        /// Index i of a table is at phase (cycles * i / length) mod 1, so the first cycle holds every phase.
        /// </summary>
        private static int MapPosition(int oldPosition, ChannelTable from, ChannelTable to)
        {
            int fromLength = from.Samples.Length, toLength = to.Samples.Length;
            double phase = (double)((long)from.Cycles * oldPosition % fromLength) / fromLength;
            return (int)Math.Round(phase * toLength / to.Cycles) % toLength;
        }

        /// <summary>Moves the channel's gain one small step toward its target, so level changes are smooth.</summary>
        private float NextGain(int channel)
        {
            float difference = targetGain[channel] - currentGain[channel];
            if (difference > maxGainStep) difference = maxGainStep;
            else if (difference < -maxGainStep) difference = -maxGainStep;
            currentGain[channel] += difference;
            return currentGain[channel];
        }

        private static T[] Filled<T>(int count, T value)
        {
            var result = new T[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = value;
            }
            return result;
        }

        /// <summary>
        /// Builds a table of <c>sampleRate / gcd</c> samples containing <c>frequency / gcd</c> complete cycles,
        /// where gcd is the greatest common divisor of the two. The last sample flows straight into the first.
        /// </summary>
        /// <param name="phaseOffsetCycles">Shifts the waveform earlier by this fraction of a cycle (0.25 = leads by 90 degrees).</param>
        public static float[] BuildTable(Waveform waveform, int sampleRate, int frequencyHz, float amplitude, out int cycles,
                                         double phaseOffsetCycles = 0)
        {
            int gcd = GreatestCommonDivisor(sampleRate, frequencyHz);
            int length = sampleRate / gcd;
            cycles = frequencyHz / gcd;
            double offset = phaseOffsetCycles - Math.Floor(phaseOffsetCycles);   // wrap into 0..1
            var result = new float[length];
            for (int i = 0; i < length; i++)
            {
                // Integer math keeps the phase exact, so 0 and 0.5 land precisely where they should
                double phase = (double)((long)cycles * i % length) / length + offset;
                if (phase >= 1.0)
                {
                    phase -= 1.0;
                }
                result[i] = (float)(amplitude * Shape(waveform, phase));
            }
            return result;
        }

        /// <summary>One cycle of the waveform for phase 0..1: positive half first, then negative (in phase with a sine).</summary>
        private static double Shape(Waveform waveform, double phase)
        {
            switch (waveform)
            {
                case Waveform.Triangle:
                    if (phase < 0.25) return 4 * phase;
                    if (phase < 0.75) return 2 - 4 * phase;
                    return 4 * phase - 4;
                case Waveform.Square:
                    // Zero exactly at the two edges keeps the table symmetrical (no DC offset)
                    if (phase == 0.0 || phase == 0.5) return 0;
                    return phase < 0.5 ? 1 : -1;
                case Waveform.RisingSawtooth:
                    return RisingRamp(phase);
                case Waveform.FallingSawtooth:
                    return -RisingRamp(phase);
                default:
                    return Math.Sin(2 * Math.PI * phase);
            }
        }

        /// <summary>
        /// Rising sawtooth in phase with a sine: climbs from 0 to +1 over the first half, drops to -1 at
        /// mid-cycle, then climbs back to 0. The sample exactly on the drop is 0 so the table stays symmetrical.
        /// </summary>
        private static double RisingRamp(double phase)
        {
            if (phase == 0.5)
            {
                return 0;
            }
            return phase < 0.5 ? 2 * phase : 2 * phase - 2;
        }

        private static int GreatestCommonDivisor(int a, int b)
        {
            while (b != 0)
            {
                int t = b;
                b = a % b;
                a = t;
            }
            return a;
        }
    }
}
