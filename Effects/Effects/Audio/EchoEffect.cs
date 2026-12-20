// Echo: repeats the sound after a set delay. Each repeat is fed back in to make the next one, so Feedback decides how
// many are heard, and a low-pass filter in that loop makes each repeat darker than the last, like a tape echo.
// The input is summed to mono for the repeats; the original sound itself keeps its stereo position.
namespace Effects.Audio
{
    public sealed class EchoEffect : AudioEffect
    {
        public const float MinDelayMs = 1f, MaxDelayMs = 2000f;
        public const float MaxFeedback = 0.95f;     // below 1, so the repeats always die away
        public const float MinToneHz = 1000f, MaxToneHz = 20000f;

        private const double SmoothingSeconds = 0.02;
        private const double DelayFadeSeconds = 0.03;   // a new delay time fades in over this long, instead of jumping
        private const double TailHoldSeconds = 1.0;     // after switching off: the repeats ring on for this long...
        private const double TailFadeSeconds = 2.0;     // ...then fade to silence over this long
        private const float Inaudible = 1e-15f;         // smaller values are set to 0, because tiny numbers are slow to compute

        // Written by the UI thread, one value at a time
        private volatile float delayMs = 400f;
        private volatile float feedback = 0.4f;
        private volatile float mix = 0.3f;
        private volatile float toneHz = 6000f;
        private volatile bool pingPong;

        // Audio thread only, once playing
        private float[] lineL = [], lineR = [];         // circular delay lines
        private int position;
        private int delay, oldDelay;                    // in samples
        private float delayFade, delayFadeStep;         // 0 = all old delay, 1 = all new
        private float smoothing;
        private float send, dryLevel, wetLevel, loop, tone, cross;      // smoothed copies of the settings
        private float filterL, filterR;
        private float tail, fadeStep, tailFadeStep;
        private int framesOff, tailHoldFrames;
        private bool idle;                              // off, and the last repeat has gone

        /// <summary>Time between repeats.</summary>
        public float DelayMs
        {
            get => delayMs;
            set => delayMs = Math.Clamp(value, MinDelayMs, MaxDelayMs);
        }

        /// <summary>Level of each repeat compared with the one before, 0 (a single repeat) to 0.95.</summary>
        public float Feedback
        {
            get => feedback;
            set => feedback = Math.Clamp(value, 0f, MaxFeedback);
        }

        /// <summary>0 = original sound only, 0.5 = both at full level, 1 = echoes only.</summary>
        public float Mix
        {
            get => mix;
            set => mix = Math.Clamp(value, 0f, 1f);
        }

        /// <summary>Cut-off of the filter in the feedback loop. Lower makes the repeats darken faster.</summary>
        public float ToneHz
        {
            get => toneHz;
            set => toneHz = Math.Clamp(value, MinToneHz, MaxToneHz);
        }

        /// <summary>True = repeats alternate left and right; false = repeats come from the centre.</summary>
        public bool PingPong
        {
            get => pingPong;
            set => pingPong = value;
        }

        protected override void OnPrepare(int sampleRate, int channels)
        {
            int length = (int)Math.Ceiling(MaxDelayMs / 1000.0 * sampleRate) + 1;
            lineL = new float[length];
            lineR = new float[length];
            position = 0;
            smoothing = (float)(1 - Math.Exp(-1 / (SmoothingSeconds * sampleRate)));
            fadeStep = (float)(1 / (SmoothingSeconds * sampleRate));
            delayFadeStep = (float)(1 / (DelayFadeSeconds * sampleRate));
            tailFadeStep = (float)(1 / (TailFadeSeconds * sampleRate));
            tailHoldFrames = (int)(TailHoldSeconds * sampleRate);
            idle = !Enabled;
            filterL = filterR = 0f;
            Wake(sampleRate, channels);
            send = idle ? 0f : 1f;
            dryLevel = idle ? 1f : DryLevel;
        }

        // Up to half way the original stays at full level while the echoes rise; beyond that the original fades out
        private float DryLevel => Math.Min(1f, 2f * (1f - mix));
        private float WetLevel => Math.Min(1f, 2f * mix);

        /// <summary>Takes up the current settings at once. Only for when nothing is sounding yet.</summary>
        private void Wake(int sampleRate, int channels)
        {
            delay = oldDelay = DelaySamples(sampleRate);
            delayFade = 1f;
            wetLevel = WetLevel;
            loop = feedback;
            tone = ToneCoefficient(sampleRate);
            cross = pingPong && channels > 1 ? 1f : 0f;
            tail = 1f;
            framesOff = 0;
        }

        private int DelaySamples(int sampleRate) => Math.Clamp((int)MathF.Round(delayMs * sampleRate / 1000f), 1, lineL.Length - 1);

        private float ToneCoefficient(int sampleRate) => 1f - MathF.Exp(-2f * MathF.PI * toneHz / sampleRate);

        protected override void ProcessBlock(float[] buffer, int offset, int frames, int channels, int sampleRate)
        {
            bool on = Enabled;
            if (idle)
            {
                if (!on)
                {
                    return;
                }
                idle = false;
                Wake(sampleRate, channels);
            }

            int wantedDelay = DelaySamples(sampleRate);
            float targetDry = on ? DryLevel : 1f, targetWet = WetLevel, targetLoop = feedback;
            float targetTone = ToneCoefficient(sampleRate);
            float targetCross = pingPong && channels > 1 ? 1f : 0f;     // one speaker cannot alternate sides

            for (int f = 0; f < frames; f++)
            {
                dryLevel += (targetDry - dryLevel) * smoothing;
                wetLevel += (targetWet - wetLevel) * smoothing;
                loop += (targetLoop - loop) * smoothing;
                tone += (targetTone - tone) * smoothing;
                cross += (targetCross - cross) * smoothing;
                if (!UpdateTail(on))
                {
                    Silence();
                    return;         // the rest of the block is already the untouched sound
                }
                if (delayFade < 1f)
                {
                    delayFade = Math.Min(1f, delayFade + delayFadeStep);
                }
                else if (delay != wantedDelay)
                {
                    oldDelay = delay;
                    delay = wantedDelay;
                    delayFade = 0f;
                }

                int left = offset + f * channels, right = channels > 1 ? left + 1 : left;
                float input = (buffer[left] + buffer[right]) * 0.5f * send;
                float echoL = ReadLine(lineL), echoR = ReadLine(lineR);

                // Ping-pong: the sound enters on the left only, and each side feeds the other
                filterL = Flush(filterL + (echoL - filterL) * tone);
                filterR = Flush(filterR + (echoR - filterR) * tone);
                lineL[position] = Limit(input + loop * (filterL + (filterR - filterL) * cross));
                lineR[position] = Limit(input * (1f - cross) + loop * (filterR + (filterL - filterR) * cross));
                position = position + 1 == lineL.Length ? 0 : position + 1;

                float wet = wetLevel * tail;
                buffer[left] = buffer[left] * dryLevel + echoL * wet;
                if (channels > 1)
                {
                    buffer[right] = buffer[right] * dryLevel + echoR * wet;
                }
            }
        }

        /// <summary>
        /// When the effect is switched off, stops sending sound in, lets the repeats ring on, then fades them.
        /// Returns false once they have gone.
        /// </summary>
        private bool UpdateTail(bool on)
        {
            if (on)
            {
                framesOff = 0;
                send = Math.Min(1f, send + fadeStep);
                tail = Math.Min(1f, tail + fadeStep);
                return true;
            }
            send = Math.Max(0f, send - fadeStep);
            if (framesOff < tailHoldFrames)
            {
                framesOff++;
                return true;
            }
            tail -= tailFadeStep;
            return tail > 0f;
        }

        private void Silence()
        {
            Array.Clear(lineL);
            Array.Clear(lineR);
            filterL = filterR = 0f;
            send = 0f;
            dryLevel = 1f;
            idle = true;
        }

        private float ReadLine(float[] line)
        {
            float now = line[Wrap(position - delay)];
            return delayFade >= 1f ? now : line[Wrap(position - oldDelay)] * (1f - delayFade) + now * delayFade;
        }

        private int Wrap(int index) => index < 0 ? index + lineL.Length : index;

        /// <summary>Leaves normal levels alone, and rounds off anything above full scale so that piled-up repeats stay below 2.</summary>
        private static float Limit(float value)
        {
            float size = Math.Abs(value);
            return size <= 1f ? Flush(value) : MathF.CopySign(1f + MathF.Tanh(size - 1f), value);
        }

        private static float Flush(float value) => Math.Abs(value) < Inaudible ? 0f : value;
    }
}
