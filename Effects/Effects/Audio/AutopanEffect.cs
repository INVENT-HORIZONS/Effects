// Autopan: sums the input to mono and sweeps it between the left and right speakers.
// A low-frequency oscillator (LFO) sets the position; an equal-power (sin/cos) pan law keeps the loudness steady.
namespace Effects.Audio
{
    public enum PanShape
    {
        Sine,
        Triangle,
        /// <summary>A square wave with rounded edges, so it hops from side to side without clicking.</summary>
        SmoothSquare
    }

    public sealed class AutopanEffect : FadingEffect
    {
        public const float MinRateHz = 0.05f;
        public const float MaxRateHz = 10f;

        private const double SmoothingSeconds = 0.02;
        private const double SquareSharpness = 6;
        private static readonly double SquareScale = 1 / Math.Tanh(SquareSharpness);

        // Written by the UI thread. Each is a single value, so the audio thread can never see half a change.
        private volatile float rateHz = 1f;
        private volatile float depth = 1f;
        private volatile int shape;

        // Audio thread only
        private readonly double[] shapeWeight = new double[3];
        private double phase;               // 0..1 through the LFO cycle
        private double smoothRate, smoothDepth, smoothing, samplePeriod;

        /// <summary>Complete left-right-left trips per second.</summary>
        public float RateHz
        {
            get => rateHz;
            set => rateHz = Math.Clamp(value, MinRateHz, MaxRateHz);
        }

        /// <summary>0 = stays in the centre, 1 = travels all the way to each side.</summary>
        public float Depth
        {
            get => depth;
            set => depth = Math.Clamp(value, 0f, 1f);
        }

        public PanShape Shape
        {
            get => (PanShape)shape;
            set => shape = (int)value;
        }

        protected override void OnPrepare(int sampleRate, int channels)
        {
            base.OnPrepare(sampleRate, channels);
            samplePeriod = 1.0 / sampleRate;
            smoothing = 1 - Math.Exp(-1 / (SmoothingSeconds * sampleRate));
            smoothRate = rateHz;
            smoothDepth = depth;
            phase = 0;
            for (int s = 0; s < shapeWeight.Length; s++)
            {
                shapeWeight[s] = s == shape ? 1 : 0;
            }
        }

        protected override void Apply(float[] buffer, int offset, int frames, int channels)
        {
            if (channels < 2)
            {
                return;     // one speaker: there is nowhere to pan to
            }
            double targetRate = rateHz, targetDepth = depth;
            int targetShape = shape;
            for (int i = offset; i < offset + frames * channels; i += channels)
            {
                smoothRate += (targetRate - smoothRate) * smoothing;
                smoothDepth += (targetDepth - smoothDepth) * smoothing;
                for (int s = 0; s < shapeWeight.Length; s++)
                {
                    shapeWeight[s] += ((s == targetShape ? 1 : 0) - shapeWeight[s]) * smoothing;
                }

                // Angle 0 = hard left, 45 degrees = centre, 90 degrees = hard right. The square root of 2 makes the
                // centre the same level as the original sound, so switching the effect on does not change the loudness.
                double angle = (1 + smoothDepth * Lfo()) * Math.PI / 4;
                double mono = (buffer[i] + buffer[i + 1]) * 0.5 * Math.Sqrt(2);
                buffer[i] = (float)(mono * Math.Cos(angle));
                buffer[i + 1] = (float)(mono * Math.Sin(angle));

                phase += smoothRate * samplePeriod;
                phase -= Math.Floor(phase);
            }
        }

        /// <summary>The position now, from -1 (left) to +1 (right). Blends the shapes while one is replacing another.</summary>
        private double Lfo()
        {
            double sine = Math.Sin(2 * Math.PI * phase);
            double triangle = phase < 0.25 ? 4 * phase : phase < 0.75 ? 2 - 4 * phase : 4 * phase - 4;
            double square = Math.Tanh(SquareSharpness * sine) * SquareScale;
            return shapeWeight[0] * sine + shapeWeight[1] * triangle + shapeWeight[2] * square;
        }
    }
}
