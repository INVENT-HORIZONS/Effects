// Stereo width: plays one side a few milliseconds after the other. The ear hears one wide sound rather than an echo,
// and places it towards the side that arrives first (the Haas, or precedence, effect).
// The catch is mono: if left and right are ever mixed together, some notes cancel and the sound turns hollow
// ("comb filtering"). MonoChangeDb measures how much is being lost.
namespace Effects.Audio
{
    public sealed class StereoWidthEffect : FadingEffect
    {
        public const float MaxDelayMs = 30f;
        public const float SilentDb = float.NegativeInfinity;

        private const double ChangeFadeSeconds = 0.03;
        private const double MeterSeconds = 0.3;
        private const double SilentPower = 1e-7;        // -70 dB

        /// <summary>What each side plays. A change fades from the old arrangement to the new one, so nothing clicks.</summary>
        private readonly record struct Arrangement(int DelayL, int DelayR, float LevelL, float LevelR);

        // Written by the UI thread, one value at a time
        private volatile float delayMs = 12f;
        private volatile float level = 1f;
        private volatile bool delayLeft;

        // Written by the audio thread, for display
        private volatile float monoChangeDb = SilentDb;

        // Audio thread only, once playing
        private float[] lineL = [], lineR = [];         // circular delay lines; the length is a power of two
        private int position, mask, sampleRate;
        private Arrangement current, previous;
        private float changeFade, changeFadeStep;       // 0 = all previous, 1 = all current
        private double stereoPower, monoPower, meterSmoothing;

        /// <summary>How much later the delayed side plays.</summary>
        public float DelayMs
        {
            get => delayMs;
            set => delayMs = Math.Clamp(value, 0f, MaxDelayMs);
        }

        /// <summary>Level of the delayed side, 0..1.</summary>
        public float Level
        {
            get => level;
            set => level = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>True = the left side is delayed, false = the right side is.</summary>
        public bool DelayLeft
        {
            get => delayLeft;
            set => delayLeft = value;
        }

        /// <summary>
        /// How much quieter the sound would be if left and right were mixed to mono: 0 dB = nothing lost, about -3 dB =
        /// the two sides are unrelated, much lower = they are cancelling. <see cref="SilentDb"/> when there is no sound.
        /// </summary>
        public float MonoChangeDb => monoChangeDb;

        private Arrangement Wanted()
        {
            int delay = (int)MathF.Round(delayMs * sampleRate / 1000f);     // whole samples: steps of about 0.02 ms, and no loss of treble
            return delayLeft ? new Arrangement(delay, 0, level, 1f) : new Arrangement(0, delay, 1f, level);
        }

        protected override void OnPrepare(int sampleRate, int channels)
        {
            base.OnPrepare(sampleRate, channels);
            this.sampleRate = sampleRate;
            int length = (int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)(MaxDelayMs / 1000 * sampleRate) + 2);
            lineL = new float[length];
            lineR = new float[length];
            mask = length - 1;
            changeFadeStep = (float)(1 / (ChangeFadeSeconds * sampleRate));
            meterSmoothing = 1 - Math.Exp(-1 / (MeterSeconds * sampleRate));
            monoChangeDb = SilentDb;
            OnWake(channels);
        }

        protected override void OnWake(int channels)
        {
            current = Wanted();
            changeFade = 1f;
            stereoPower = monoPower = 0;
        }

        /// <summary>Keeps the delay lines filled, so that the delayed side is ready to fade in without a click.</summary>
        protected override void WhileOff(float[] buffer, int offset, int frames, int channels)
        {
            monoChangeDb = SilentDb;
            if (channels < 2)
            {
                return;
            }
            for (int i = offset; i < offset + frames * channels; i += channels)
            {
                lineL[position] = buffer[i];
                lineR[position] = buffer[i + 1];
                position = (position + 1) & mask;
            }
        }

        protected override void Apply(float[] buffer, int offset, int frames, int channels)
        {
            if (channels < 2)
            {
                return;     // one speaker: there is no width to add
            }
            Arrangement wanted = Wanted();
            if (changeFade >= 1f && wanted != current)
            {
                previous = current;
                current = wanted;
                changeFade = 0f;
            }
            for (int i = offset; i < offset + frames * channels; i += channels)
            {
                lineL[position] = buffer[i];
                lineR[position] = buffer[i + 1];
                float left = lineL[(position - current.DelayL) & mask] * current.LevelL;
                float right = lineR[(position - current.DelayR) & mask] * current.LevelR;
                if (changeFade < 1f)
                {
                    changeFade = Math.Min(1f, changeFade + changeFadeStep);
                    float oldLeft = lineL[(position - previous.DelayL) & mask] * previous.LevelL;
                    float oldRight = lineR[(position - previous.DelayR) & mask] * previous.LevelR;
                    left = oldLeft + (left - oldLeft) * changeFade;
                    right = oldRight + (right - oldRight) * changeFade;
                }
                position = (position + 1) & mask;
                buffer[i] = left;
                buffer[i + 1] = right;

                double sum = left + right;
                stereoPower += ((left * left + right * right) * 0.5 - stereoPower) * meterSmoothing;
                monoPower += (sum * sum * 0.25 - monoPower) * meterSmoothing;
            }
            monoChangeDb = stereoPower < SilentPower ? SilentDb : (float)(10 * Math.Log10(Math.Max(monoPower / stereoPower, 1e-6)));
        }
    }
}
