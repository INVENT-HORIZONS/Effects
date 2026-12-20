// Phaser: adds the sound to a copy of itself that has been through a chain of all-pass filters. An all-pass filter leaves
// every frequency at the same level but shifts its phase, by 90 degrees at its "break" frequency. Where the whole chain
// shifts by an odd multiple of 180 degrees, the copy cancels the original and leaves a notch: one for every two stages.
// A low-frequency oscillator (LFO) sweeps the break frequency, and the notches sweep with it.
//
//   One stage:  AP(z) = (a + 1/z) / (1 + a/z),   a = (t - 1) / (t + 1),   t = tan(pi * break / sampleRate)
//   Overall:    H = dry + wet * AP^N / (1 - k * AP^N),   k = feedback
//
// The feedback loop is solved exactly for each sample, rather than with the usual one-sample delay, so the sound
// follows the formula at every frequency. It is stable because |AP| = 1 and |k| is kept below 1.
using System.Numerics;

namespace Effects.Audio
{
    public enum PhaserShape
    {
        Sine,
        Triangle
    }

    public sealed class PhaserEffect : FadingEffect
    {
        public const int MinStages = 2, MaxStages = 12;
        public const float MinRateHz = 0.02f, MaxRateHz = 10f;
        public const float MinBreakHz = 50f, MaxBreakHz = 10000f;
        public const float MaxFeedback = 0.95f;

        private const double SmoothingSeconds = 0.02;
        private const double StageFadeSeconds = 0.05;
        private const double Inaudible = 1e-20;

        // Written by the UI thread, one value at a time
        private volatile float rateHz = 0.5f;
        private volatile float depth = 1f;
        private volatile float lowHz = 200f, highHz = 2000f;
        private volatile float feedback = 0.2f;
        private volatile float mix = 0.5f;
        private volatile float stereoDegrees;
        private volatile int stages = 4;
        private volatile int shape;

        // Written by the audio thread, for display
        private volatile float breakHzLeft, breakHzRight;

        // Audio thread only, once playing
        private readonly Chain left = new(), right = new(), oldLeft = new(), oldRight = new();
        private int currentStages, oldStages;
        private float stageFade, stageFadeStep;         // 0 = all old number of stages, 1 = all new
        private int sampleRate;
        private double phase;                           // 0..1 through the LFO cycle
        private double smoothing, smoothRate, smoothDepth, smoothLow, smoothHigh, smoothFeedback, smoothMix, smoothStereo, triangle;

        public float RateHz
        {
            get => rateHz;
            set => rateHz = Math.Clamp(value, MinRateHz, MaxRateHz);
        }

        /// <summary>How much of the range from <see cref="LowHz"/> to <see cref="HighHz"/> is swept. 0 = stays in the middle.</summary>
        public float Depth
        {
            get => depth;
            set => depth = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>One end of the sweep. If it is above <see cref="HighHz"/>, the two simply swap.</summary>
        public float LowHz
        {
            get => lowHz;
            set => lowHz = Math.Clamp(value, MinBreakHz, MaxBreakHz);
        }

        public float HighHz
        {
            get => highHz;
            set => highHz = Math.Clamp(value, MinBreakHz, MaxBreakHz);
        }

        /// <summary>Resonance, -0.95 to 0.95. Sharpens the peaks between the notches; negative values move them.</summary>
        public float Feedback
        {
            get => feedback;
            set => feedback = Math.Clamp(value, -MaxFeedback, MaxFeedback);
        }

        /// <summary>0 = original sound only, 0.5 = equal parts (deepest notches), 1 = filtered sound only.</summary>
        public float Mix
        {
            get => mix;
            set => mix = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>How far the right side's sweep runs ahead of the left's, 0 to 180 degrees.</summary>
        public float StereoDegrees
        {
            get => stereoDegrees;
            set => stereoDegrees = Math.Clamp(value, 0f, 180f);
        }

        /// <summary>Number of all-pass stages: an even number from 2 to 12.</summary>
        public int Stages
        {
            get => stages;
            set => stages = Math.Clamp(value / 2 * 2, MinStages, MaxStages);
        }

        public PhaserShape Shape
        {
            get => (PhaserShape)shape;
            set => shape = (int)value;
        }

        /// <summary>Where the sweep is now on each side, or 0 while the effect is off.</summary>
        public float BreakHzLeft => breakHzLeft;
        public float BreakHzRight => breakHzRight;

        /// <summary>The middle of the sweep, half way by ear between the two ends.</summary>
        public float CentreHz => MathF.Sqrt(lowHz * highHz);

        // ---- Theory, used by the plot on the Phaser tab ----

        /// <summary>The effect's level at one frequency, in dB, with the sweep stopped at a given break frequency.</summary>
        public static double ResponseDb(double hz, double breakHz, int stages, double feedback, double mix, double sampleRate)
        {
            double a = Coefficient(breakHz, sampleRate);
            Complex delay = Complex.FromPolarCoordinates(1, -2 * Math.PI * hz / sampleRate);
            Complex chain = Complex.Pow((a + delay) / (1 + a * delay), stages);
            (double dry, double wet) = Levels(mix, feedback);
            return 20 * Math.Log10(Math.Max((dry + wet * chain / (1 - feedback * chain)).Magnitude, 1e-6));
        }

        private static double Coefficient(double breakHz, double sampleRate)
        {
            double t = Math.Tan(Math.PI * Math.Min(breakHz, sampleRate * 0.45) / sampleRate);
            return (t - 1) / (t + 1);
        }

        /// <summary>
        /// Levels of the original and filtered sound, scaled so that the loudness stays about the same at most settings. Both
        /// are scaled equally, so the notches do not change. The power of H is dry^2 + wet^2 / (1 - k^2) on average across the
        /// notches, and (dry + wet / (1 - k))^2 well below and above them, where AP^N is 1. The scaling uses the mean of the two.
        /// </summary>
        private static (double Dry, double Wet) Levels(double mix, double feedback)
        {
            double dry = Math.Cos(mix * Math.PI / 2), wet = Math.Sin(mix * Math.PI / 2);
            double across = dry * dry + wet * wet / (1 - feedback * feedback), ends = dry + wet / (1 - feedback);
            double level = 1 / Math.Sqrt((across + ends * ends) / 2);
            return (dry * level, wet * level);
        }

        // ---- Audio thread ----

        protected override void OnPrepare(int sampleRate, int channels)
        {
            base.OnPrepare(sampleRate, channels);
            this.sampleRate = sampleRate;
            smoothing = 1 - Math.Exp(-1 / (SmoothingSeconds * sampleRate));
            stageFadeStep = (float)(1 / (StageFadeSeconds * sampleRate));
            phase = 0;
            breakHzLeft = breakHzRight = 0f;
            OnWake(channels);
        }

        protected override void WhileOff(float[] buffer, int offset, int frames, int channels)
        {
            breakHzLeft = breakHzRight = 0f;
        }

        protected override void OnWake(int channels)
        {
            left.Reset();
            right.Reset();
            currentStages = stages;
            stageFade = 1f;
            smoothRate = rateHz;
            smoothDepth = depth;
            smoothLow = Math.Log(lowHz);
            smoothHigh = Math.Log(highHz);
            smoothFeedback = feedback;
            smoothMix = mix;
            smoothStereo = stereoDegrees / 360;
            triangle = Shape == PhaserShape.Triangle ? 1 : 0;
        }

        protected override void Apply(float[] buffer, int offset, int frames, int channels)
        {
            int wantedStages = stages;
            if (stageFade >= 1f && wantedStages != currentStages)
            {
                oldLeft.CopyFrom(left);
                oldRight.CopyFrom(right);
                oldStages = currentStages;
                currentStages = wantedStages;
                stageFade = 0f;
            }

            double targetRate = rateHz, targetDepth = depth, targetLow = Math.Log(lowHz), targetHigh = Math.Log(highHz);
            double targetFeedback = feedback, targetMix = mix, targetStereo = stereoDegrees / 360, targetTriangle = Shape == PhaserShape.Triangle ? 1 : 0;
            double hzLeft = 0, hzRight = 0;
            for (int i = offset; i < offset + frames * channels; i += channels)
            {
                smoothRate += (targetRate - smoothRate) * smoothing;
                smoothDepth += (targetDepth - smoothDepth) * smoothing;
                smoothLow += (targetLow - smoothLow) * smoothing;
                smoothHigh += (targetHigh - smoothHigh) * smoothing;
                smoothFeedback += (targetFeedback - smoothFeedback) * smoothing;
                smoothMix += (targetMix - smoothMix) * smoothing;
                smoothStereo += (targetStereo - smoothStereo) * smoothing;
                triangle += (targetTriangle - triangle) * smoothing;
                (double dry, double wet) = Levels(smoothMix, smoothFeedback);

                hzLeft = SweepHz(phase);
                buffer[i] = ProcessSample(buffer[i], hzLeft, dry, wet, left, oldLeft);
                if (channels > 1)
                {
                    hzRight = SweepHz(phase + smoothStereo);
                    buffer[i + 1] = ProcessSample(buffer[i + 1], hzRight, dry, wet, right, oldRight);
                }

                stageFade = Math.Min(1f, stageFade + stageFadeStep);
                phase += smoothRate / sampleRate;
                phase -= Math.Floor(phase);
            }
            breakHzLeft = (float)hzLeft;
            breakHzRight = (float)(channels > 1 ? hzRight : hzLeft);
        }

        private float ProcessSample(float input, double breakHz, double dry, double wet, Chain chain, Chain oldChain)
        {
            double a = Coefficient(breakHz, sampleRate);
            double filtered = chain.Process(input, a, smoothFeedback, currentStages);
            if (stageFade < 1f)
            {
                double old = oldChain.Process(input, a, smoothFeedback, oldStages);
                filtered = old + (filtered - old) * stageFade;
            }
            return (float)(input * dry + filtered * wet);
        }

        /// <summary>The sweep moves evenly in octaves, which is how the ear judges pitch.</summary>
        private double SweepHz(double at)
        {
            double p = at - Math.Floor(at);
            double sine = Math.Sin(2 * Math.PI * p);
            double straight = p < 0.25 ? 4 * p : p < 0.75 ? 2 - 4 * p : 4 * p - 4;
            double lfo = sine + (straight - sine) * triangle;
            double middle = (smoothLow + smoothHigh) / 2, reach = (smoothHigh - smoothLow) / 2;
            return Math.Exp(middle + reach * smoothDepth * lfo);
        }

        /// <summary>The all-pass stages of one channel, with feedback round the whole chain.</summary>
        private sealed class Chain
        {
            private readonly double[] state = new double[MaxStages];

            public void Reset() => Array.Clear(state);

            public void CopyFrom(Chain other) => Array.Copy(other.state, state, state.Length);

            public double Process(double input, double a, double feedback, int stages)
            {
                // The chain's output is (gain * its input + stored), and its input is (input + feedback * its output).
                // Solving the two together gives the output with no delay in the loop.
                double gain = 1, stored = 0;
                for (int s = 0; s < stages; s++)
                {
                    gain *= a;
                    stored = a * stored + state[s];
                }
                double output = (gain * input + stored) / (1 - feedback * gain);
                double x = input + feedback * output;
                for (int s = 0; s < stages; s++)
                {
                    double y = a * x + state[s];
                    double next = x - a * y;
                    state[s] = Math.Abs(next) < Inaudible ? 0 : next;       // tiny numbers are slow to compute
                    x = y;
                }
                return output;
            }
        }
    }
}
