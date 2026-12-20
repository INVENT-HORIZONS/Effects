// The plug-in shape every effect follows, plus a base class that gives each one a click-free on/off switch.
// Effects run one after another in a fixed order, so any number of them can be on at the same time.
namespace Effects.Audio
{
    /// <summary>Changes a block of interleaved samples in place.</summary>
    public interface IAudioEffect
    {
        /// <summary>Called before playback starts, never during it. Allocate delay lines and the like here.</summary>
        void Prepare(int sampleRate, int channels);

        /// <summary>Runs on the audio thread: no allocation, locks, files or UI.</summary>
        void Process(float[] buffer, int offset, int frames, int channels, int sampleRate);
    }

    /// <summary>Base class for effects: an on/off switch, and audio delivered in small blocks.</summary>
    public abstract class AudioEffect : IAudioEffect
    {
        protected const int BlockFrames = 256;

        private volatile bool enabled;

        /// <summary>Safe to change from the UI thread while playing.</summary>
        public bool Enabled
        {
            get => enabled;
            set => enabled = value;
        }

        public void Prepare(int sampleRate, int channels) => OnPrepare(sampleRate, channels);

        public void Process(float[] buffer, int offset, int frames, int channels, int sampleRate)
        {
            while (frames > 0)
            {
                int block = Math.Min(frames, BlockFrames);
                ProcessBlock(buffer, offset, block, channels, sampleRate);
                offset += block * channels;
                frames -= block;
            }
        }

        protected abstract void OnPrepare(int sampleRate, int channels);

        /// <summary>Processes up to <see cref="BlockFrames"/> frames in place, whether the effect is on or off. Audio thread.</summary>
        protected abstract void ProcessBlock(float[] buffer, int offset, int frames, int channels, int sampleRate);
    }

    /// <summary>
    /// Base class for effects that can simply fade in and out. When <see cref="AudioEffect.Enabled"/> changes, the sound
    /// fades between the untouched and the processed signal over 20 ms. While off, the audio passes through bit for bit.
    /// </summary>
    public abstract class FadingEffect : AudioEffect
    {
        private const double FadeSeconds = 0.02;

        private float[] dry = [];
        private float mix;          // 0 = untouched, 1 = fully processed
        private float mixStep;

        /// <summary>Overrides must call this base method.</summary>
        protected override void OnPrepare(int sampleRate, int channels)
        {
            dry = new float[BlockFrames * channels];
            mixStep = (float)(1.0 / (FadeSeconds * sampleRate));
            mix = Enabled ? 1f : 0f;
        }

        protected override void ProcessBlock(float[] buffer, int offset, int frames, int channels, int sampleRate)
        {
            float target = Enabled ? 1f : 0f;
            if (mix == 0f && target == 0f)
            {
                WhileOff(buffer, offset, frames, channels);
                return;
            }
            if (mix == 0f)
            {
                OnWake(channels);
            }
            if (mix == 1f && target == 1f)
            {
                Apply(buffer, offset, frames, channels);
                return;
            }
            Array.Copy(buffer, offset, dry, 0, frames * channels);
            Apply(buffer, offset, frames, channels);
            for (int f = 0; f < frames; f++)
            {
                mix = target > mix ? Math.Min(target, mix + mixStep) : Math.Max(target, mix - mixStep);
                for (int c = 0; c < channels; c++)
                {
                    int i = f * channels + c;
                    buffer[offset + i] = dry[i] + (buffer[offset + i] - dry[i]) * mix;
                }
            }
        }

        /// <summary>Called on the audio thread just before the effect starts again after being off.</summary>
        protected virtual void OnWake(int channels)
        {
        }

        /// <summary>Called for each block while the effect is off, to listen to the sound without changing it. Audio thread.</summary>
        protected virtual void WhileOff(float[] buffer, int offset, int frames, int channels)
        {
        }

        /// <summary>Processes a block fully wet, in place. Audio thread.</summary>
        protected abstract void Apply(float[] buffer, int offset, int frames, int channels);
    }
}
