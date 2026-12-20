#nullable disable
// Converts raw captured audio bytes into float samples in the range -1..+1,
// whatever sample format the device uses (32-bit float, or 16/24/32-bit integer PCM).
using System;
using NAudio.Dmo;
using NAudio.Wave;

namespace Effects.Audio
{
    public class SampleConverter
    {
        private readonly bool isFloat;
        private readonly int bytesPerSample;

        public SampleConverter(WaveFormat format)
        {
            isFloat = IsFloatFormat(format);
            bytesPerSample = format.BitsPerSample / 8;
            if (!isFloat && bytesPerSample != 2 && bytesPerSample != 3 && bytesPerSample != 4)
            {
                throw new NotSupportedException($"Unsupported sample format: {format}");
            }
        }

        /// <summary>True if the device delivers 32-bit float samples, false for integer PCM.</summary>
        public bool IsFloat => isFloat;

        /// <summary>Converts bytes to interleaved floats; returns the number of samples written.</summary>
        public int Convert(byte[] buffer, int byteCount, ref float[] output)
        {
            int sampleCount = byteCount / bytesPerSample;
            if (output == null || output.Length < sampleCount)
            {
                output = new float[sampleCount];
            }
            for (int i = 0; i < sampleCount; i++)
            {
                output[i] = ReadSample(buffer, i * bytesPerSample);
            }
            return sampleCount;
        }

        private float ReadSample(byte[] buffer, int offset)
        {
            if (isFloat)
            {
                return BitConverter.ToSingle(buffer, offset);
            }
            switch (bytesPerSample)
            {
                case 2: return BitConverter.ToInt16(buffer, offset) / 32768f;
                case 3: return ((buffer[offset] << 8) | (buffer[offset + 1] << 16) | (buffer[offset + 2] << 24)) / 2147483648f;
                default: return BitConverter.ToInt32(buffer, offset) / 2147483648f;
            }
        }

        private static bool IsFloatFormat(WaveFormat format)
        {
            if (format.Encoding == WaveFormatEncoding.IeeeFloat)
            {
                return true;
            }
            var extensible = format as WaveFormatExtensible;
            return extensible != null && extensible.SubFormat == AudioMediaSubtypes.MEDIASUBTYPE_IEEE_FLOAT;
        }
    }
}
