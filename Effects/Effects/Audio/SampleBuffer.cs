#nullable disable
// Thread-safe rolling buffer that keeps the most recent audio samples for each channel.
// The capture thread writes into it; the UI thread takes snapshots to draw and scans it for triggers.
// Every sample has a position: the count of samples written before it since capture started. Positions
// let a trigger found at one sample be displayed from exactly that sample, even after more audio arrives.
using System;

namespace Effects.Audio
{
    public class SampleBuffer
    {
        private readonly float[][] channels;
        private readonly object sync = new object();
        private long totalWritten;   // the sample at position p lives at index p % Capacity

        public SampleBuffer(int channelCount, int capacity)
        {
            ChannelCount = channelCount;
            Capacity = capacity;
            channels = new float[channelCount][];
            for (int c = 0; c < channelCount; c++)
            {
                channels[c] = new float[capacity];
            }
        }

        public int ChannelCount { get; }
        public int Capacity { get; }

        /// <summary>Samples per channel written since creation (or the last Clear); also the position the next sample will get.</summary>
        public long TotalWritten
        {
            get
            {
                lock (sync)
                {
                    return totalWritten;
                }
            }
        }

        /// <summary>Appends interleaved samples (ch0, ch1, ch0, ch1, ...).</summary>
        public void Write(float[] interleaved, int sampleCount)
        {
            lock (sync)
            {
                for (int i = 0; i + ChannelCount <= sampleCount; i += ChannelCount)
                {
                    int index = (int)(totalWritten % Capacity);
                    for (int c = 0; c < ChannelCount; c++)
                    {
                        channels[c][index] = interleaved[i + c];
                    }
                    totalWritten++;
                }
            }
        }

        /// <summary>Copies the newest <paramref name="count"/> samples of a channel, oldest first.</summary>
        public float[] Snapshot(int channel, int count)
        {
            count = Math.Min(count, Capacity);
            var result = new float[count];
            lock (sync)
            {
                Copy(channel, totalWritten - count, result);
            }
            return result;
        }

        /// <summary>
        /// Copies <paramref name="count"/> samples of a channel starting at a position. Returns null if that
        /// stretch is not (or no longer) in the buffer: not all written yet, or already overwritten.
        /// Positions before 0 (before capture started) read as silence.
        /// </summary>
        public float[] Snapshot(int channel, long start, int count)
        {
            lock (sync)
            {
                if (start < totalWritten - Capacity || start + count > totalWritten)
                {
                    return null;
                }
                var result = new float[count];
                Copy(channel, start, result);
                return result;
            }
        }

        /// <summary>
        /// Looks through positions <paramref name="from"/> (inclusive) to <paramref name="to"/> (exclusive) for the
        /// first sample where the channel crosses <paramref name="level"/>: rising means the sample before was
        /// below the level and this one is at or above it; falling is the reverse. Returns its position, or -1.
        /// </summary>
        public long FindCrossing(int channel, long from, long to, float level, bool rising)
        {
            lock (sync)
            {
                from = Math.Max(from, Math.Max(1, totalWritten - Capacity + 1));   // need the sample before, still in the buffer
                to = Math.Min(to, totalWritten);
                float[] data = channels[channel];
                for (long p = from; p < to; p++)
                {
                    float before = data[(int)((p - 1) % Capacity)];
                    float current = data[(int)(p % Capacity)];
                    if (rising ? (before < level && current >= level) : (before > level && current <= level))
                    {
                        return p;
                    }
                }
                return -1;
            }
        }

        /// <summary>Caller holds the lock. Positions before 0 (nothing written yet) read as silence.</summary>
        private void Copy(int channel, long start, float[] result)
        {
            float[] data = channels[channel];
            for (int i = 0; i < result.Length; i++)
            {
                long p = start + i;
                result[i] = p < 0 ? 0f : data[(int)(p % Capacity)];
            }
        }

        public void Clear()
        {
            lock (sync)
            {
                foreach (float[] channel in channels)
                {
                    Array.Clear(channel, 0, channel.Length);
                }
                totalWritten = 0;
            }
        }
    }
}
