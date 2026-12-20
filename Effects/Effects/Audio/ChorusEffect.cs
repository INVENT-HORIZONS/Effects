// Chorus: mixes the sound with one to four slightly delayed copies of itself ("voices"). Low-frequency oscillators (LFOs)
// keep changing each delay, which bends the pitch of the copies up and down a little, like several players in unison.
// Left and right have their own delay lines, so stereo sound, and the movement of the autopan, are kept.
namespace Effects.Audio
{
    public enum ChorusShape
    {
        Sine,
        Triangle
    }

    public sealed class ChorusEffect : FadingEffect
    {
        public const int MaxVoices = 4;
        public const float MinDelayMs = 5f, MaxDelayMs = 40f;
        public const float MinRateHz = 0.05f, MaxRateHz = 5f;
        public const float MaxDepthMs = 10f;
        public const float MaxFeedback = 0.5f;

        private const float ShortestDelayMs = 1f;           // the swing is reduced if it would go below this
        private const double SmoothingSeconds = 0.02;
        private const double VoicingFadeSeconds = 0.05;

        /// <summary>The settings that decide where the voices read from. A change fades from the old voices to the new ones.</summary>
        private readonly record struct Voicing(float DelayMs, float DepthMs, int Voices, ChorusShape Shape, float Width);

        // Written by the UI thread, one value at a time
        private volatile float rateHz = 0.8f;
        private volatile float depthMs = 3f;
        private volatile float delayMs = 20f;
        private volatile float width = 1f;
        private volatile float mix = 0.5f;
        private volatile float feedback;
        private volatile int voices = 2;
        private volatile int shape;

        // Audio thread only, once playing
        private float[] lineL = [], lineR = [];             // circular delay lines; the length is a power of two
        private int position, mask, sampleRate;
        private VoiceSet current = new(), previous = new();
        private Voicing currentVoicing;
        private float voicingFade, voicingFadeStep;         // 0 = all previous voices, 1 = all current voices
        private double phase;                               // 0..1 through the LFO cycle
        private float smoothing, smoothRate, dryLevel, wetLevel, loop;

        /// <summary>Speed of the pitch movement.</summary>
        public float RateHz
        {
            get => rateHz;
            set => rateHz = Math.Clamp(value, MinRateHz, MaxRateHz);
        }

        /// <summary>How far each delay travels, from its shortest to its longest.</summary>
        public float DepthMs
        {
            get => depthMs;
            set => depthMs = Math.Clamp(value, 0f, MaxDepthMs);
        }

        /// <summary>The delay that the voices move around.</summary>
        public float DelayMs
        {
            get => delayMs;
            set => delayMs = Math.Clamp(value, MinDelayMs, MaxDelayMs);
        }

        public int Voices
        {
            get => voices;
            set => voices = Math.Clamp(value, 1, MaxVoices);
        }

        public ChorusShape Shape
        {
            get => (ChorusShape)shape;
            set => shape = (int)value;
        }

        /// <summary>0 = left and right get the same voices, 1 = voices fully spread across the speakers.</summary>
        public float Width
        {
            get => width;
            set => width = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>0 = original sound only, 0.5 = equal parts, 1 = voices only. The loudness stays about the same throughout.</summary>
        public float Mix
        {
            get => mix;
            set => mix = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>How much of the voices is sent round again, for a more metallic sound.</summary>
        public float Feedback
        {
            get => feedback;
            set => feedback = Math.Clamp(value, 0f, MaxFeedback);
        }

        private Voicing WantedVoicing(int channels) => new(delayMs, depthMs, voices, Shape, channels > 1 ? width : 0f);

        private float DryLevel => MathF.Cos(mix * MathF.PI / 2);
        private float WetLevel => MathF.Sin(mix * MathF.PI / 2);

        protected override void OnPrepare(int sampleRate, int channels)
        {
            base.OnPrepare(sampleRate, channels);
            this.sampleRate = sampleRate;
            int longest = (int)((MaxDelayMs + MaxDepthMs / 2) / 1000 * sampleRate) + 4;
            int length = (int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)longest);
            lineL = new float[length];
            lineR = new float[length];
            mask = length - 1;
            smoothing = (float)(1 - Math.Exp(-1 / (SmoothingSeconds * sampleRate)));
            voicingFadeStep = (float)(1 / (VoicingFadeSeconds * sampleRate));
            phase = 0;
            OnWake(channels);
        }

        /// <summary>Keeps the delay lines filled, so that the voices are ready to fade in without a click.</summary>
        protected override void WhileOff(float[] buffer, int offset, int frames, int channels)
        {
            for (int i = offset; i < offset + frames * channels; i += channels)
            {
                lineL[position] = buffer[i];
                lineR[position] = channels > 1 ? buffer[i + 1] : 0f;
                position = (position + 1) & mask;
            }
        }

        /// <summary>Takes up the current settings at once: nothing is sounding yet.</summary>
        protected override void OnWake(int channels)
        {
            currentVoicing = WantedVoicing(channels);
            current.Configure(currentVoicing, sampleRate);
            voicingFade = 1f;
            smoothRate = rateHz;
            dryLevel = DryLevel;
            wetLevel = WetLevel;
            loop = 0f;      // glides up: the delay lines hold no feedback yet
        }

        protected override void Apply(float[] buffer, int offset, int frames, int channels)
        {
            Voicing wanted = WantedVoicing(channels);
            if (voicingFade >= 1f && wanted != currentVoicing)
            {
                (previous, current) = (current, previous);
                current.Configure(wanted, sampleRate);
                currentVoicing = wanted;
                voicingFade = 0f;
            }

            float targetRate = rateHz, targetDry = DryLevel, targetWet = WetLevel, targetLoop = feedback;
            for (int i = offset; i < offset + frames * channels; i += channels)
            {
                smoothRate += (targetRate - smoothRate) * smoothing;
                dryLevel += (targetDry - dryLevel) * smoothing;
                wetLevel += (targetWet - wetLevel) * smoothing;
                loop += (targetLoop - loop) * smoothing;

                buffer[i] = ProcessSample(buffer[i], lineL, right: false);
                if (channels > 1)
                {
                    buffer[i + 1] = ProcessSample(buffer[i + 1], lineR, right: true);
                }

                voicingFade = Math.Min(1f, voicingFade + voicingFadeStep);
                position = (position + 1) & mask;
                phase += smoothRate / sampleRate;
                phase -= Math.Floor(phase);
            }
        }

        private float ProcessSample(float input, float[] line, bool right)
        {
            line[position] = input;     // the feedback is added below, once the voices have been read
            (float wet, float average) = current.Read(line, position, phase, right);
            if (voicingFade < 1f)
            {
                (float oldWet, float oldAverage) = previous.Read(line, position, phase, right);
                wet = oldWet + (wet - oldWet) * voicingFade;
                average = oldAverage + (average - oldAverage) * voicingFade;
            }
            line[position] = AudioMath.Limit(input + average * loop);
            return input * dryLevel + wet * wetLevel;
        }

        /// <summary>One arrangement of voices: their delays, LFO phases and places between the speakers.</summary>
        private sealed class VoiceSet
        {
            private readonly float[] gainL = new float[MaxVoices], gainR = new float[MaxVoices];
            private int count;
            private float centre, swing;        // in samples
            private ChorusShape shape;
            private double rightPhase;          // how far the right side's LFOs run ahead of the left's

            public void Configure(Voicing voicing, int sampleRate)
            {
                count = voicing.Voices;
                shape = voicing.Shape;
                // A quarter of a cycle apart, except that with four voices this would match another voice exactly
                rightPhase = voicing.Width * (count == 4 ? 0.125 : 0.25);
                centre = voicing.DelayMs * sampleRate / 1000f;
                swing = Math.Min(voicing.DepthMs / 2, voicing.DelayMs - ShortestDelayMs) * sampleRate / 1000f;
                // High notes in different voices add up by power, low notes almost in step. This falls between the two
                // corrections, so changing the number of voices moves the loudness by 3 dB at most.
                float level = MathF.Sqrt(2f) * MathF.Pow(count, -0.75f);
                for (int v = 0; v < count; v++)
                {
                    float place = count == 1 ? 0f : voicing.Width * (2f * v / (count - 1) - 1f);       // -1 = left, +1 = right
                    float angle = (1f + place) * MathF.PI / 4;
                    gainL[v] = level * MathF.Cos(angle);
                    gainR[v] = level * MathF.Sin(angle);
                }
            }

            /// <summary>Returns the voices mixed for one side, and their plain average for the feedback.</summary>
            public (float Wet, float Average) Read(float[] line, int position, double phase, bool right)
            {
                float[] gain = right ? gainR : gainL;
                double start = right ? phase + rightPhase : phase;
                float wet = 0f, sum = 0f;
                for (int v = 0; v < count; v++)
                {
                    float sample = ReadBetween(line, position, centre + swing * Lfo(start + (double)v / count));
                    wet += sample * gain[v];
                    sum += sample;
                }
                return (wet, sum / count);
            }

            private float Lfo(double at)
            {
                if (shape == ChorusShape.Sine)
                {
                    return (float)Math.Sin(2 * Math.PI * at);
                }
                double p = at - Math.Floor(at);
                return (float)(p < 0.25 ? 4 * p : p < 0.75 ? 2 - 4 * p : 4 * p - 4);
            }

            /// <summary>Reads a delay that falls between samples, using a smooth (cubic Hermite) curve through the four nearest.</summary>
            private static float ReadBetween(float[] line, int position, float delay)
            {
                int mask = line.Length - 1;
                int whole = (int)delay;
                float t = delay - whole;
                float a = line[(position - whole + 1) & mask], b = line[(position - whole) & mask];
                float c = line[(position - whole - 1) & mask], d = line[(position - whole - 2) & mask];
                float slope = (c - a) * 0.5f;
                float bend = a - 2.5f * b + 2f * c - 0.5f * d;
                float twist = (d - a) * 0.5f + (b - c) * 1.5f;
                return ((twist * t + bend) * t + slope) * t + b;
            }
        }
    }
}
