// Reverb: the sound of a room, made by a feedback delay network (FDN).
//
//   input -> pre-delay -+-> early reflections (a few single echoes per side) ------------------+-> width -> cuts -> mix
//                       +-> all-pass diffusers -> 8 delay lines, mixed and fed back each pass -+
//
// The feedback goes through a Hadamard matrix, which spreads every line evenly over all eight without adding or losing
// any energy. The fading is therefore set only by one gain and one low-pass filter per line, worked out from the decay
// time. The line lengths are different prime numbers of samples, so that their echoes rarely coincide.
namespace Effects.Audio
{
    public sealed class ReverbEffect : AudioEffect
    {
        public const float MaxPreDelayMs = 200f;
        public const float MinDecaySeconds = 0.2f, MaxDecaySeconds = 10f;
        public const float MinLowCutHz = 20f, MaxLowCutHz = 1000f;
        public const float MinHighCutHz = 1000f, MaxHighCutHz = 20000f;

        /// <summary>Damping sets the decay time at this frequency.</summary>
        public const double DampingHz = 5000;

        private const int Lines = 8;
        private const double SmoothingSeconds = 0.02;
        private const double MoveSeconds = 0.06;        // new delay lengths fade in over this long, instead of jumping
        private const double MaxTailHoldSeconds = 3;    // after switching off: the tail rings for the decay time or this long...
        private const double TailFadeSeconds = 2;       // ...then fades to silence over this long
        private const double SmallestSize = 0.15;       // delay lengths at size 0, compared with size 1
        private const double ModulationMs = 0.2;        // how far the line lengths wander at full modulation
        private const double Headroom = 0.25;           // the network runs at this level, so that loud notes stay clear of the limiter
        private const double MaxDiffusion = 0.75;

        private static readonly double[] LineMs = [47.3, 55.9, 61.7, 71.3, 79.9, 87.1, 97.3, 109.7];     // at size 1
        private static readonly double[] WanderHz = [0.31, 0.43, 0.53, 0.61, 0.73, 0.83, 0.97, 1.09];
        private static readonly double[] InputSigns = [1, 1, -1, 1, 1, -1, -1, -1];
        private static readonly double[] LeftSigns = [1, -1, 1, 1, -1, 1, -1, -1], RightSigns = [1, 1, -1, 1, -1, -1, 1, -1];
        private static readonly double[] EarlyLeftMs = [7.9, 14.3, 20.9, 29.3, 38.7, 49.1, 61.3];        // at size 1
        private static readonly double[] EarlyRightMs = [9.7, 12.1, 23.3, 27.1, 41.9, 46.3, 64.9];
        private static readonly double[] EarlyGains = [0.6, -0.48, 0.4, 0.33, -0.26, 0.21, -0.17];        // squares add up to 1
        private static readonly double[] DiffuserLeftMs = [4.77, 3.6, 12.73, 9.31], DiffuserRightMs = [5.31, 3.07, 11.87, 8.61];

        // Written by the UI thread, one value at a time
        private volatile float preDelayMs = 25f;
        private volatile float decaySeconds = 2.2f;
        private volatile float size = 0.65f;
        private volatile float damping = 0.45f;
        private volatile float lowCutHz = 80f;
        private volatile float highCutHz = 9000f;
        private volatile float diffusion = 0.75f;
        private volatile float early = 0.35f;
        private volatile float modulation = 0.2f;
        private volatile float width = 1f;
        private volatile float mix = 0.35f;
        private volatile bool freeze;

        // Audio thread only, once playing
        private int sampleRate;
        private float[] inputLeft = [], inputRight = [];        // circular, for the pre-delay and early reflections
        private int inputMask, inputPosition;
        private readonly float[][] lines = new float[Lines][];  // circular
        private int lineMask, linePosition;
        private readonly double[] filtered = new double[Lines], outputs = new double[Lines], wander = new double[Lines], wanderStep = new double[Lines];
        private readonly Ramp[] gains = new Ramp[Lines], poles = new Ramp[Lines];
        private readonly AllPass[] diffusersLeft = new AllPass[DiffuserLeftMs.Length], diffusersRight = new AllPass[DiffuserRightMs.Length];
        private Layout layout = new(), oldLayout = new();
        private double layoutFade, layoutFadeStep;              // 0 = all old layout, 1 = all new
        private float shapedPreDelay, shapedSize;               // the settings that the current layout was made from
        private Ramp send, dryLevel, wetLevel, tailLevel, earlyLevel, diffuse, middle, side, lowCut, highCut, modulationDepth;
        private Filter cutsLeft, cutsRight;
        private double clock;                                   // seconds, for the modulation
        private double tail, tailFadeStep;
        private int framesOff;
        private bool idle;                                      // off, and the tail has gone

        /// <summary>Gap between the sound and its reverb.</summary>
        public float PreDelayMs
        {
            get => preDelayMs;
            set => preDelayMs = Math.Clamp(value, 0f, MaxPreDelayMs);
        }

        /// <summary>RT60: the time the tail takes to fall by 60 dB.</summary>
        public float DecaySeconds
        {
            get => decaySeconds;
            set => decaySeconds = Math.Clamp(value, MinDecaySeconds, MaxDecaySeconds);
        }

        /// <summary>Spacing of the echoes that make up the room, 0..1.</summary>
        public float Size
        {
            get => size;
            set => size = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>How much sooner the treble dies away, 0..1. At 1 it lasts a tenth of the decay time.</summary>
        public float Damping
        {
            get => damping;
            set => damping = Math.Clamp(value, 0f, 1f);
        }

        public float LowCutHz
        {
            get => lowCutHz;
            set => lowCutHz = Math.Clamp(value, MinLowCutHz, MaxLowCutHz);
        }

        public float HighCutHz
        {
            get => highCutHz;
            set => highCutHz = Math.Clamp(value, MinHighCutHz, MaxHighCutHz);
        }

        /// <summary>Smears sharp sounds before they reach the network, 0..1. At 0 the separate echoes can be heard.</summary>
        public float Diffusion
        {
            get => diffusion;
            set => diffusion = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>Level of the early reflections, 0..1.</summary>
        public float Early
        {
            get => early;
            set => early = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>Slow wandering of the delays, 0..1, which hides metallic ringing.</summary>
        public float Modulation
        {
            get => modulation;
            set => modulation = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>0 = the reverb comes from the centre, 1 = fully spread.</summary>
        public float Width
        {
            get => width;
            set => width = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>0 = original sound only, 0.5 = both at full level, 1 = reverb only.</summary>
        public float Mix
        {
            get => mix;
            set => mix = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>Holds the present tail for ever, and lets nothing new into the reverb.</summary>
        public bool Freeze
        {
            get => freeze;
            set => freeze = value;
        }

        protected override void OnPrepare(int sampleRate, int channels)
        {
            this.sampleRate = sampleRate;
            int inputLength = PowerOfTwo((MaxPreDelayMs + EarlyRightMs[^1]) / 1000 * sampleRate + 2);
            inputLeft = new float[inputLength];
            inputRight = new float[inputLength];
            inputMask = inputLength - 1;
            int lineLength = PowerOfTwo((LineMs[^1] + ModulationMs) / 1000 * sampleRate + 200);      // room to round up to a prime
            for (int i = 0; i < Lines; i++)
            {
                lines[i] = new float[lineLength];
            }
            lineMask = lineLength - 1;
            for (int i = 0; i < diffusersLeft.Length; i++)
            {
                diffusersLeft[i] = new AllPass((int)(DiffuserLeftMs[i] / 1000 * sampleRate));
                diffusersRight[i] = new AllPass((int)(DiffuserRightMs[i] / 1000 * sampleRate));
            }
            layoutFadeStep = 1 / (MoveSeconds * sampleRate);
            tailFadeStep = 1 / (TailFadeSeconds * sampleRate);
            inputPosition = linePosition = 0;
            clock = 0;
            Silence();
            if (Enabled)
            {
                Wake();
                send.Set(freeze ? 0 : 1);
                dryLevel.Set(DryLevel);
            }
        }

        private static int PowerOfTwo(double atLeast) => (int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)Math.Ceiling(atLeast));

        // Up to half way the original stays at full level while the reverb rises; beyond that the original fades out
        private double DryLevel => Math.Min(1, 2 * (1 - mix));

        /// <summary>Takes up the current settings at once. Only for when nothing is sounding yet.</summary>
        private void Wake()
        {
            idle = false;
            tail = 1;
            framesOff = 0;
            Shape();
            layoutFade = 1;
            Aim(1, 1, true);
        }

        private void Silence()
        {
            Array.Clear(inputLeft);
            Array.Clear(inputRight);
            foreach (float[] line in lines)
            {
                Array.Clear(line);
            }
            for (int i = 0; i < diffusersLeft.Length; i++)
            {
                diffusersLeft[i].Clear();
                diffusersRight[i].Clear();
            }
            Array.Clear(filtered);
            cutsLeft = cutsRight = default;
            send.Set(0);
            dryLevel.Set(1);
            idle = true;
        }

        /// <summary>Works out the delay lengths for the current settings, and starts fading over to them.</summary>
        private void Shape()
        {
            (layout, oldLayout) = (oldLayout, layout);
            shapedPreDelay = preDelayMs;
            shapedSize = size;
            double scale = (SmallestSize + (1 - SmallestSize) * shapedSize) * sampleRate / 1000;
            layout.PreDelay = (int)(shapedPreDelay * sampleRate / 1000);
            for (int i = 0; i < Lines; i++)
            {
                layout.Line[i] = NextPrime((int)(LineMs[i] * scale));
            }
            for (int i = 0; i < EarlyGains.Length; i++)
            {
                layout.EarlyLeft[i] = layout.PreDelay + (int)(EarlyLeftMs[i] * scale);
                layout.EarlyRight[i] = layout.PreDelay + (int)(EarlyRightMs[i] * scale);
            }
            layoutFade = 0;
        }

        private static int NextPrime(int number)
        {
            for (number |= 1; ; number += 2)
            {
                int divisor = 3;
                while (divisor * divisor <= number && number % divisor != 0)
                {
                    divisor += 2;
                }
                if (divisor * divisor > number)
                {
                    return number;
                }
            }
        }

        /// <summary>Points every smoothed value at its setting for the next block.</summary>
        /// <param name="amount">How much of the way to go in this block, 0..1.</param>
        private void Aim(double amount, int frames, bool on)
        {
            bool frozen = freeze && on;     // switching off releases a frozen tail
            double decay = decaySeconds, trebleDecay = decay * (1 - 0.9 * damping), power = 0;
            double cosine = Math.Cos(2 * Math.PI * Math.Min(DampingHz / sampleRate, 0.45));
            for (int i = 0; i < Lines; i++)
            {
                // Each pass through a line has to fade the sound by as much as the decay time asks for in that time
                double seconds = (double)layout.Line[i] / sampleRate;
                double gain = Math.Pow(10, -3 * seconds / decay);
                power += gain * gain / Lines;

                // The pole of (1-p) / (1 - p z^-1) that brings the gain at DampingHz down to the treble's share
                double ratio = Math.Max(0.05, Math.Pow(10, -3 * seconds / trebleDecay) / gain), squared = ratio * ratio, pole = 0;
                if (squared < 0.999999)
                {
                    double half = (1 - squared * cosine) / (1 - squared);
                    pole = half - Math.Sqrt(half * half - 1);
                }
                gains[i].Aim(frozen ? 1 : gain, amount, frames);
                poles[i].Aim(frozen ? 0 : pole, amount, frames);
                wanderStep[i] = (Math.Sin(2 * Math.PI * (WanderHz[i] * (clock + (double)frames / sampleRate) + i / (double)Lines)) - wander[i]) / frames;
            }
            clock += (double)frames / sampleRate;

            // A steady sound builds up to 1 / (1 - power) in the network. This brings every decay time to the same level.
            tailLevel.Aim(Math.Sqrt((1 - power) / 2) / Headroom, amount, frames);
            earlyLevel.Aim(early, amount, frames);
            diffuse.Aim(diffusion * MaxDiffusion, amount, frames);
            modulationDepth.Aim(frozen ? 0 : modulation * ModulationMs / 1000 * sampleRate, amount, frames);    // a still network loses nothing
            double spread = Math.Sqrt(2 / (1 + width * width)) / 2;     // keeps the loudness as it narrows
            middle.Aim(spread, amount, frames);
            side.Aim(spread * width, amount, frames);
            lowCut.Aim(Math.Tan(Math.PI * Math.Min(lowCutHz / sampleRate, 0.45)), amount, frames);
            highCut.Aim(Math.Tan(Math.PI * Math.Min(highCutHz / sampleRate, 0.45)), amount, frames);
            wetLevel.Aim(Math.Min(1, 2 * mix), amount, frames);
        }

        protected override void ProcessBlock(float[] buffer, int offset, int frames, int channels, int sampleRate)
        {
            bool on = Enabled;
            if (idle)
            {
                if (!on)
                {
                    return;
                }
                Wake();
            }
            if (layoutFade >= 1 && (shapedPreDelay != preDelayMs || shapedSize != size))
            {
                Shape();
            }
            double amount = 1 - Math.Exp(-frames / (SmoothingSeconds * sampleRate));
            Aim(amount, frames, on);
            send.Aim(on && !freeze ? 1 : 0, amount, frames);
            dryLevel.Aim(on ? DryLevel : 1, amount, frames);

            double holdSeconds = Math.Min(decaySeconds, MaxTailHoldSeconds);
            framesOff = on ? 0 : Math.Min(framesOff + frames, sampleRate * 10);
            double tailStep = on ? 1 / (SmoothingSeconds * sampleRate) : framesOff > holdSeconds * sampleRate ? -tailFadeStep : 0;
            for (int f = 0; f < frames; f++)
            {
                tail = Math.Min(1, tail + tailStep);
                double dry = dryLevel.Next();
                if (tail <= 0)
                {
                    Silence();
                    return;         // the rest of the block is already the untouched sound
                }
                int left = offset + f * channels, right = channels > 1 ? left + 1 : left;
                double level = send.Next(), wet = wetLevel.Next() * tail;
                Step(buffer[left] * level, buffer[right] * level, out double wetLeft, out double wetRight);
                buffer[left] = (float)(buffer[left] * dry + wetLeft * wet);
                if (channels > 1)
                {
                    buffer[right] = (float)(buffer[right] * dry + wetRight * wet);
                }
            }
        }

        /// <summary>Moves the whole reverb on by one sample.</summary>
        private void Step(double left, double right, out double wetLeft, out double wetRight)
        {
            inputLeft[inputPosition] = (float)left;
            inputRight[inputPosition] = (float)right;
            ReadInput(layout, out double feedLeft, out double feedRight, out double nearLeft, out double nearRight);
            if (layoutFade < 1)
            {
                layoutFade = Math.Min(1, layoutFade + layoutFadeStep);
                ReadInput(oldLayout, out double a, out double b, out double c, out double d);
                feedLeft = a + (feedLeft - a) * layoutFade;
                feedRight = b + (feedRight - b) * layoutFade;
                nearLeft = c + (nearLeft - c) * layoutFade;
                nearRight = d + (nearRight - d) * layoutFade;
            }
            inputPosition = (inputPosition + 1) & inputMask;

            double coefficient = diffuse.Next();
            for (int i = 0; i < diffusersLeft.Length; i++)
            {
                feedLeft = diffusersLeft[i].Process(feedLeft, coefficient);
                feedRight = diffusersRight[i].Process(feedRight, coefficient);
            }

            double tailLeft = 0, tailRight = 0, depth = modulationDepth.Next();
            for (int i = 0; i < Lines; i++)
            {
                wander[i] += wanderStep[i];
                double move = (1 + wander[i]) * depth;
                double now = Read(lines[i], layout.Line[i] + move);
                if (layoutFade < 1)
                {
                    double old = Read(lines[i], oldLayout.Line[i] + move);
                    now = old + (now - old) * layoutFade;
                }
                tailLeft += now * LeftSigns[i];
                tailRight += now * RightSigns[i];
                double pole = poles[i].Next();
                filtered[i] = now + (filtered[i] - now) * pole;
                outputs[i] = filtered[i] * gains[i].Next();
            }
            Mix8(outputs);
            for (int i = 0; i < Lines; i++)
            {
                // Left goes into the even lines and right into the odd ones; the matrix soon spreads both everywhere
                double feed = ((i & 1) == 0 ? feedLeft : feedRight) * InputSigns[i] * (0.5 * Headroom);
                lines[i][linePosition] = AudioMath.Limit((float)(outputs[i] + feed));
            }
            linePosition = (linePosition + 1) & lineMask;

            double tailGain = tailLevel.Next(), nearGain = earlyLevel.Next();
            double outLeft = tailLeft * tailGain + nearLeft * nearGain, outRight = tailRight * tailGain + nearRight * nearGain;
            double mid = (outLeft + outRight) * middle.Next(), difference = (outLeft - outRight) * side.Next();
            double low = lowCut.Next(), high = highCut.Next();
            wetLeft = cutsLeft.Process(mid + difference, low, high);
            wetRight = cutsRight.Process(mid - difference, low, high);
        }

        private void ReadInput(Layout at, out double feedLeft, out double feedRight, out double nearLeft, out double nearRight)
        {
            feedLeft = inputLeft[(inputPosition - at.PreDelay) & inputMask];
            feedRight = inputRight[(inputPosition - at.PreDelay) & inputMask];
            nearLeft = nearRight = 0;
            for (int i = 0; i < EarlyGains.Length; i++)
            {
                // Every second reflection crosses to the other side
                bool cross = (i & 1) == 1;
                nearLeft += (cross ? inputRight : inputLeft)[(inputPosition - at.EarlyLeft[i]) & inputMask] * EarlyGains[i];
                nearRight += (cross ? inputLeft : inputRight)[(inputPosition - at.EarlyRight[i]) & inputMask] * EarlyGains[i];
            }
        }

        /// <summary>Reads between samples with a cubic Lagrange curve, which is exact at whole numbers and keeps the treble.</summary>
        private double Read(float[] line, double delay)
        {
            int whole = (int)delay, at = linePosition - whole;
            double t = delay - whole, b = line[at & lineMask];
            if (t == 0)
            {
                return b;
            }
            double a = line[(at + 1) & lineMask], c = line[(at - 1) & lineMask], d = line[(at - 2) & lineMask];
            return -a * t * (t - 1) * (t - 2) / 6 + b * (t + 1) * (t - 1) * (t - 2) / 2
                 - c * (t + 1) * t * (t - 2) / 2 + d * (t + 1) * t * (t - 1) / 6;
        }

        /// <summary>Multiplies by the 8 x 8 Hadamard matrix, scaled so that the total energy stays the same.</summary>
        private static void Mix8(double[] v)
        {
            for (int half = 1; half < Lines; half *= 2)
            {
                for (int i = 0; i < Lines; i++)
                {
                    if ((i & half) == 0)
                    {
                        (v[i], v[i + half]) = (v[i] + v[i + half], v[i] - v[i + half]);
                    }
                }
            }
            double scale = 1 / Math.Sqrt(Lines);
            for (int i = 0; i < Lines; i++)
            {
                v[i] *= scale;
            }
        }

        /// <summary>One set of delay lengths, in samples.</summary>
        private sealed class Layout
        {
            public int PreDelay;
            public readonly int[] Line = new int[Lines];
            public readonly int[] EarlyLeft = new int[EarlyGains.Length], EarlyRight = new int[EarlyGains.Length];
        }

        /// <summary>A setting that glides to its new value in straight lines, one per block.</summary>
        private struct Ramp
        {
            private double value, step;

            public void Set(double to) => (value, step) = (to, 0);

            public void Aim(double target, double amount, int frames)
            {
                if (amount >= 1)
                {
                    Set(target);
                }
                else
                {
                    step = (target - value) * amount / frames;
                }
            }

            public double Next() => value += step;
        }

        /// <summary>Delays different frequencies by different amounts, without changing their level.</summary>
        private sealed class AllPass(int length)
        {
            private readonly float[] line = new float[length];
            private int position;

            public void Clear() => Array.Clear(line);

            public double Process(double input, double coefficient)
            {
                double old = line[position], into = input - coefficient * old;
                line[position] = AudioMath.Flush((float)into);
                position = position + 1 == line.Length ? 0 : position + 1;
                return old + coefficient * into;
            }
        }

        /// <summary>The low cut and high cut: two state-variable filters, 12 dB per octave, which can be moved while they run.</summary>
        private struct Filter
        {
            private const double Damping = 1.4142135623730951;      // no bump at the corner

            private double low1, low2, high1, high2;

            public double Process(double input, double lowCut, double highCut)
            {
                input -= Run(input, lowCut, ref low1, ref low2, out double band) + Damping * band;
                return Run(input, highCut, ref high1, ref high2, out _);
            }

            private static double Run(double input, double g, ref double s1, ref double s2, out double band)
            {
                double into = input - s2;
                band = (s1 + g * into) / (1 + g * (g + Damping));
                double low = s2 + g * band;
                s1 = Flush(2 * band - s1);
                s2 = Flush(2 * low - s2);
                return low;
            }

            private static double Flush(double value) => Math.Abs(value) < 1e-15 ? 0 : value;
        }
    }
}
