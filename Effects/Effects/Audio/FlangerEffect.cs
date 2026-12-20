// Flanger: adds the sound to a copy of itself a few milliseconds late, and sweeps that delay. The two cancel at evenly
// spaced frequencies, which makes a comb of notches that rises and falls. Feedback turns the gaps between into sharp peaks.
//
//   y[n] = x[n] + g1 x[n-M] + g2 y[n-M],   H(z) = (1 + g1 z^-M) / (1 - g2 z^-M)
//
// With g1 > 0 the notches are at (2m+1) / (2 * delay), and with g2 > 0 the peaks are at m / delay. Both terms use one
// delay line, which holds w[n] = x[n] + g2 w[n-M]; the output is then w[n] + g1 w[n-M].
//
// Through-zero mode delays the direct sound as well, by the delay setting. The sweep then passes through the point where
// both arrive together, as with two tape machines. With a negative mix they cancel completely at that moment.
using System.Numerics;

namespace Effects.Audio
{
    public enum FlangerShape
    {
        Sine,
        Triangle
    }

    public sealed class FlangerEffect : FadingEffect
    {
        public const float MinRateHz = 0.02f, MaxRateHz = 10f;
        public const float MinDelayMs = 0.1f, MaxDelayMs = 10f;
        public const float MaxFeedback = 0.95f;

        private const double SweepRatio = 4;            // at full depth the delay goes from a quarter to four times the setting,
        private const double LongestDelayMs = 20;       // or less where that would take it past this or ShortestDelay
        private const double ShortestDelay = 2;         // in samples: the interpolation needs one newer sample than this
        private const double VintageHz = 5000;          // roughly the dull top end of an analog delay chip
        private const double SmoothingSeconds = 0.02;
        private const double DelaySmoothingSeconds = 0.06;      // slower, because moving the delay bends the pitch

        // Written by the UI thread, one value at a time
        private volatile float rateHz = 0.2f;
        private volatile float depth = 0.8f;
        private volatile float delayMs = 2f;
        private volatile float mix = 1f;
        private volatile float feedback = 0.5f;
        private volatile float stereoDegrees;
        private volatile int shape;
        private volatile bool throughZero, vintage;

        // Written by the audio thread, for display
        private volatile float delayMsLeft, delayMsRight;

        // Audio thread only, once playing
        private readonly Comb left = new(), right = new();
        private int sampleRate;
        private double phase;                           // 0..1 through the LFO cycle
        private double smoothing, delaySmoothing;
        private double smoothRate, smoothDepth, smoothDelay, smoothMix, smoothFeedback, smoothStereo, smoothZero, smoothTone, triangle;

        public float RateHz
        {
            get => rateHz;
            set => rateHz = Math.Clamp(value, MinRateHz, MaxRateHz);
        }

        /// <summary>How far the delay is swept either side of <see cref="DelayMs"/>, 0..1.</summary>
        public float Depth
        {
            get => depth;
            set => depth = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>The middle of the sweep.</summary>
        public float DelayMs
        {
            get => delayMs;
            set => delayMs = Math.Clamp(value, MinDelayMs, MaxDelayMs);
        }

        /// <summary>Level of the delayed copy (g1), -1 to 1. Negative values turn it upside down, which swaps notches and peaks.</summary>
        public float Mix
        {
            get => mix;
            set => mix = Math.Clamp(value, -1f, 1f);
        }

        /// <summary>Resonance (g2), -0.95 to 0.95.</summary>
        public float Feedback
        {
            get => feedback;
            set => feedback = Math.Clamp(value, -MaxFeedback, MaxFeedback);
        }

        /// <summary>How far the right side's sweep runs ahead of the left's, 0 to 180 degrees.</summary>
        public float StereoDegrees
        {
            get => stereoDegrees;
            set => stereoDegrees = Math.Clamp(value, 0f, 180f);
        }

        public FlangerShape Shape
        {
            get => (FlangerShape)shape;
            set => shape = (int)value;
        }

        public bool ThroughZero
        {
            get => throughZero;
            set => throughZero = value;
        }

        /// <summary>Softens the treble of the delayed copy, like an analog flanger.</summary>
        public bool Vintage
        {
            get => vintage;
            set => vintage = value;
        }

        /// <summary>The delay on each side now, or 0 while the effect is off.</summary>
        public float DelayMsLeft => delayMsLeft;
        public float DelayMsRight => delayMsRight;

        // ---- Theory, used by the graph on the Flanger tab ----

        /// <summary>The effect's level at one frequency, in dB, with the sweep stopped at a given delay.</summary>
        /// <param name="directMs">Delay of the direct sound: 0, or the delay setting in through-zero mode.</param>
        public static double ResponseDb(double hz, double delayMs, double directMs, double mix, double feedback, bool vintage, double sampleRate)
        {
            double angle = -2 * Math.PI * hz / 1000;
            double tone = vintage ? ToneCoefficient(sampleRate) : 1;
            Complex copy = Complex.FromPolarCoordinates(1, angle * delayMs) * tone
                         / (1 - (1 - tone) * Complex.FromPolarCoordinates(1, -2 * Math.PI * hz / sampleRate));
            Complex direct = Complex.FromPolarCoordinates(1, angle * directMs);
            return 20 * Math.Log10(Math.Max(Level(mix, feedback) * ((direct + mix * copy) / (1 - feedback * copy)).Magnitude, 1e-6));
        }

        private static double ToneCoefficient(double sampleRate) => 1 - Math.Exp(-2 * Math.PI * VintageHz / sampleRate);

        /// <summary>
        /// Input level that keeps the loudness about the same at most settings. Averaged across the comb, the power of H is
        /// (1 + g1^2 + 2 g1 g2) / (1 - g2^2). In the deep bass it is ((1 + g1) / (1 - g2))^2, which is given a small weight.
        /// </summary>
        private static double Level(double mix, double feedback)
        {
            double across = (1 + mix * mix + 2 * mix * feedback) / (1 - feedback * feedback);
            double bass = (1 + mix) / (1 - feedback);
            return 1 / Math.Sqrt(0.96 * across + 0.04 * bass * bass);
        }

        // ---- Audio thread ----

        protected override void OnPrepare(int sampleRate, int channels)
        {
            base.OnPrepare(sampleRate, channels);
            this.sampleRate = sampleRate;
            smoothing = 1 - Math.Exp(-1 / (SmoothingSeconds * sampleRate));
            delaySmoothing = 1 - Math.Exp(-1 / (DelaySmoothingSeconds * sampleRate));
            int longest = (int)(LongestDelayMs / 1000 * sampleRate) + 4;
            left.Prepare(longest);
            right.Prepare(longest);
            phase = 0;
            delayMsLeft = delayMsRight = 0f;
            OnWake(channels);
        }

        /// <summary>Keeps the delay lines filled, so that the copy is ready to fade in without a click.</summary>
        protected override void WhileOff(float[] buffer, int offset, int frames, int channels)
        {
            delayMsLeft = delayMsRight = 0f;
            double level = Level(mix, 0);
            for (int i = offset; i < offset + frames * channels; i += channels)
            {
                left.Fill(buffer[i] * level);
                right.Fill(channels > 1 ? buffer[i + 1] * level : 0);
            }
        }

        protected override void OnWake(int channels)
        {
            smoothRate = rateHz;
            smoothDepth = depth;
            smoothDelay = Math.Log(delayMs);
            smoothMix = mix;
            smoothFeedback = 0;         // glides up: the delay lines hold no feedback yet
            smoothStereo = stereoDegrees / 360;
            smoothZero = throughZero ? 1 : 0;
            smoothTone = vintage ? ToneCoefficient(sampleRate) : 1;
            triangle = Shape == FlangerShape.Triangle ? 1 : 0;
        }

        protected override void Apply(float[] buffer, int offset, int frames, int channels)
        {
            double targetRate = rateHz, targetDepth = depth, targetDelay = Math.Log(delayMs), targetMix = mix, targetFeedback = feedback;
            double targetStereo = stereoDegrees / 360, targetZero = throughZero ? 1 : 0, targetTriangle = Shape == FlangerShape.Triangle ? 1 : 0;
            double targetTone = vintage ? ToneCoefficient(sampleRate) : 1;
            double samplesPerMs = sampleRate / 1000.0;
            double delayLeft = 0, delayRight = 0;
            for (int i = offset; i < offset + frames * channels; i += channels)
            {
                smoothRate += (targetRate - smoothRate) * smoothing;
                smoothDepth += (targetDepth - smoothDepth) * smoothing;
                smoothDelay += (targetDelay - smoothDelay) * delaySmoothing;
                smoothMix += (targetMix - smoothMix) * smoothing;
                smoothFeedback += (targetFeedback - smoothFeedback) * smoothing;
                smoothStereo += (targetStereo - smoothStereo) * smoothing;
                smoothZero += (targetZero - smoothZero) * smoothing;
                smoothTone += (targetTone - smoothTone) * smoothing;
                triangle += (targetTriangle - triangle) * smoothing;

                double level = Level(smoothMix, smoothFeedback);
                double centre = Math.Exp(smoothDelay) * samplesPerMs;
                delayLeft = SweptDelay(centre, phase);
                buffer[i] = (float)left.Process(buffer[i] * level, delayLeft, centre, smoothZero, smoothMix, smoothFeedback, smoothTone);
                if (channels > 1)
                {
                    delayRight = SweptDelay(centre, phase + smoothStereo);
                    buffer[i + 1] = (float)right.Process(buffer[i + 1] * level, delayRight, centre, smoothZero, smoothMix, smoothFeedback, smoothTone);
                }
                phase += smoothRate / sampleRate;
                phase -= Math.Floor(phase);
            }
            delayMsLeft = (float)(delayLeft / samplesPerMs);
            delayMsRight = channels > 1 ? (float)(delayRight / samplesPerMs) : delayMsLeft;
        }

        /// <summary>Sweeps by equal ratios, so that the notches move evenly in octaves.</summary>
        private double SweptDelay(double centre, double at)
        {
            double sine = Math.Sin(2 * Math.PI * at);
            double lfo = sine + (AudioMath.Triangle(at) - sine) * triangle;
            double ratio = Math.Min(SweepRatio, Math.Min(LongestDelayMs / 1000 * sampleRate / centre, centre / ShortestDelay));
            return Math.Max(ShortestDelay, centre * Math.Pow(ratio, smoothDepth * lfo));
        }

        /// <summary>The delay line of one channel.</summary>
        private sealed class Comb
        {
            private float[] line = [];      // circular; the length is a power of two
            private int mask, position;
            private double filtered;

            public void Prepare(int longest)
            {
                line = new float[(int)BitOperations.RoundUpToPowerOf2((uint)longest)];
                mask = line.Length - 1;
                position = 0;
                filtered = 0;
            }

            public void Fill(double input)
            {
                line[position] = (float)input;
                position = (position + 1) & mask;
                filtered = 0;
            }

            public double Process(double input, double delay, double directDelay, double throughZero, double mix, double feedback, double tone)
            {
                filtered += (Read(delay) - filtered) * tone;    // tone = 1 leaves it unfiltered
                float now = AudioMath.Limit((float)(input + feedback * filtered));
                line[position] = now;
                double direct = now;
                if (throughZero > 0.0001)
                {
                    direct += (Read(Math.Max(ShortestDelay, directDelay)) - now) * throughZero;
                }
                position = (position + 1) & mask;
                return direct + mix * filtered;
            }

            /// <summary>
            /// Reads between samples with a cubic Lagrange curve through the four nearest. Unlike an all-pass interpolator it
            /// remembers nothing, so it cannot ring when the delay moves quickly, and it never amplifies inside the feedback loop.
            /// </summary>
            private double Read(double delay)
            {
                int whole = (int)delay;
                double t = delay - whole;
                double a = line[(position - whole + 1) & mask], b = line[(position - whole) & mask];
                double c = line[(position - whole - 1) & mask], d = line[(position - whole - 2) & mask];
                return -a * t * (t - 1) * (t - 2) / 6 + b * (t + 1) * (t - 1) * (t - 2) / 2
                     - c * (t + 1) * t * (t - 2) / 2 + d * (t + 1) * t * (t - 1) / 6;
            }
        }
    }
}
