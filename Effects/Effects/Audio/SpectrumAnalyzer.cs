#nullable disable
// Computes a magnitude spectrum (in dBFS) from a block of audio samples using a Hann-windowed FFT.
using System;
using NAudio.Dsp;

namespace Effects.Audio
{
    public static class SpectrumAnalyzer
    {
        /// <summary>Lowest level reported, in dBFS; quieter bins are clamped to this.</summary>
        public const float FloorDb = -120f;

        /// <summary>
        /// Returns size/2 magnitudes in dBFS, where bin i is at frequency i * sampleRate / size.
        /// A full-scale sine wave reads close to 0 dBFS. The sample count must be a power of two.
        /// </summary>
        public static float[] ComputeDb(float[] samples)
        {
            int size = samples.Length;
            int log2 = (int)Math.Round(Math.Log(size, 2));
            if (1 << log2 != size)
            {
                throw new ArgumentException("Sample count must be a power of two.", nameof(samples));
            }
            var data = new Complex[size];
            for (int i = 0; i < size; i++)
            {
                data[i].X = (float)(samples[i] * FastFourierTransform.HannWindow(i, size));
            }
            FastFourierTransform.FFT(true, log2, data);
            return ToDecibels(data);
        }

        private static float[] ToDecibels(Complex[] data)
        {
            // NAudio's forward FFT divides by N; x2 for the one-sided spectrum, x2 for the Hann window's 0.5 gain.
            const double AmplitudeScale = 4.0;
            var result = new float[data.Length / 2];
            for (int i = 0; i < result.Length; i++)
            {
                double magnitude = Math.Sqrt(data[i].X * data[i].X + data[i].Y * data[i].Y) * AmplitudeScale;
                double db = 20 * Math.Log10(Math.Max(magnitude, 1e-12));
                result[i] = (float)Math.Max(db, FloorDb);
            }
            return result;
        }
    }
}
