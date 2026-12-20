// Small calculations shared by the effects that have feedback loops.
namespace Effects.Audio
{
    internal static class AudioMath
    {
        private const float Inaudible = 1e-15f;     // smaller values are set to 0, because tiny numbers are slow to compute

        public static float Flush(float value) => Math.Abs(value) < Inaudible ? 0f : value;

        /// <summary>Leaves normal levels alone, and rounds off anything above full scale so that a feedback loop stays below 2.</summary>
        public static float Limit(float value)
        {
            float size = Math.Abs(value);
            return size <= 1f ? Flush(value) : MathF.CopySign(1f + MathF.Tanh(size - 1f), value);
        }
    }
}
