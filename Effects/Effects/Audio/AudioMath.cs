// Small calculations shared by the effects.
namespace Effects.Audio
{
    internal static class AudioMath
    {
        private const float Inaudible = 1e-15f;     // smaller values are set to 0, because tiny numbers are slow to compute

        /// <summary>A triangle wave from -1 to 1 that starts at 0 and rises, like a sine. One cycle is 0 to 1.</summary>
        public static double Triangle(double at)
        {
            double p = at - Math.Floor(at);
            return p < 0.25 ? 4 * p : p < 0.75 ? 2 - 4 * p : 4 * p - 4;
        }

        public static float Flush(float value) => Math.Abs(value) < Inaudible ? 0f : value;

        /// <summary>Leaves normal levels alone, and rounds off anything above full scale so that a feedback loop stays below 2.</summary>
        public static float Limit(float value)
        {
            float size = Math.Abs(value);
            return size <= 1f ? Flush(value) : MathF.CopySign(1f + MathF.Tanh(size - 1f), value);
        }
    }
}
