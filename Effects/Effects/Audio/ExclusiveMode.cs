// Support for WASAPI exclusive mode, where this program talks to the sound hardware without the Windows mixer.
// Delay is lower, but no other program can use the device, and Windows no longer converts formats:
// both devices must run at one shared sample rate, in a format their hardware accepts.
using System.Runtime.InteropServices;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace Effects.Audio
{
    public static class ExclusiveMode
    {
        /// <summary>Finds formats for both devices at one common sample rate. Throws, in plain words, if there is none.</summary>
        public static (WaveFormat Input, WaveFormat Output) FindFormats(MMDevice input, MMDevice output)
        {
            using AudioClient inClient = input.AudioClient;
            using AudioClient outClient = output.AudioClient;
            int[] rates = [outClient.MixFormat.SampleRate, 48000, 44100, 96000];
            foreach (int rate in rates.Distinct())
            {
                WaveFormat? inFormat = FindFormat(inClient, rate, [inClient.MixFormat.Channels, 2, 1]);
                WaveFormat? outFormat = FindFormat(outClient, rate, [outClient.MixFormat.Channels, 2]);
                if (inFormat != null && outFormat != null)
                {
                    return (inFormat, outFormat);
                }
            }
            throw new NotSupportedException("These two devices have no sample rate in common in exclusive mode. Clear the Exclusive mode box and try again.");
        }

        private static WaveFormat? FindFormat(AudioClient client, int rate, int[] channelChoices)
        {
            foreach (int channels in channelChoices.Distinct())
            {
                WaveFormat[] candidates =
                [
                    new WaveFormatExtensible(rate, 24, channels),
                    new WaveFormatExtensible(rate, 32, channels),       // 32-bit float
                    new WaveFormatExtensible(rate, 16, channels),
                    new WaveFormat(rate, 16, channels)
                ];
                foreach (WaveFormat format in candidates)
                {
                    if (client.IsFormatSupported(AudioClientShareMode.Exclusive, format))
                    {
                        return format;
                    }
                }
            }
            return null;
        }

        /// <summary>The requested buffer, raised to the shortest one that the device allows.</summary>
        public static int ClampBufferMs(MMDevice device, int bufferMs)
        {
            using AudioClient client = device.AudioClient;
            return Math.Max(bufferMs, (int)Math.Ceiling(client.MinimumDevicePeriod / 10000.0));
        }
    }

    /// <summary>
    /// Exclusive-mode recording. NAudio's WasapiCapture does not handle the buffer sizes that many sound chips
    /// insist on in this mode, so this class opens the device itself.
    /// </summary>
    public sealed class ExclusiveCapture : IWaveIn
    {
        private const int BufferSizeNotAligned = unchecked((int)0x88890019);
        private const int DeviceTimeoutMs = 2000;

        private readonly AudioClient client;
        private readonly AutoResetEvent ready = new(false);
        private Thread? thread;
        private volatile bool stopping;

        public event EventHandler<WaveInEventArgs>? DataAvailable;
        public event EventHandler<StoppedEventArgs>? RecordingStopped;

        public ExclusiveCapture(MMDevice device, WaveFormat format, int bufferMs)
        {
            WaveFormat = format;
            client = Open(device, format, bufferMs);
            client.SetEventHandle(ready.SafeWaitHandle.DangerousGetHandle());
        }

        public WaveFormat WaveFormat { get; set; }

        private static AudioClient Open(MMDevice device, WaveFormat format, int bufferMs)
        {
            AudioClient client = device.AudioClient;
            try
            {
                long duration = bufferMs * 10000L;      // in 100 ns units
                try
                {
                    Initialize(client, format, duration);
                }
                catch (COMException ex) when (ex.HResult == BufferSizeNotAligned)
                {
                    // The device now reports the nearest size it can use: start again with exactly that
                    duration = (long)Math.Round(10_000_000.0 * client.BufferSize / format.SampleRate);
                    client.Dispose();
                    client = device.AudioClient;
                    Initialize(client, format, duration);
                }
                return client;
            }
            catch
            {
                client.Dispose();
                throw;
            }
        }

        private static void Initialize(AudioClient client, WaveFormat format, long duration)
        {
            client.Initialize(AudioClientShareMode.Exclusive, AudioClientStreamFlags.EventCallback, duration, duration, format, Guid.Empty);
        }

        public void StartRecording()
        {
            thread = new Thread(Run) { IsBackground = true, Name = "Exclusive capture", Priority = ThreadPriority.Highest };
            thread.Start();
        }

        private void Run()
        {
            Exception? error = null;
            try
            {
                ProAudioThread.Enter();
                AudioCaptureClient source = client.AudioCaptureClient;
                int frameBytes = WaveFormat.BlockAlign;
                var data = new byte[client.BufferSize * frameBytes];
                client.Start();
                while (!stopping)
                {
                    if (!ready.WaitOne(DeviceTimeoutMs))
                    {
                        throw new TimeoutException("The input device stopped sending audio.");
                    }
                    if (!stopping)
                    {
                        ReadBlock(source, data, frameBytes);
                    }
                }
                client.Stop();
            }
            catch (Exception ex)
            {
                error = ex;     // usually the device was unplugged: the owner is told, and disposes this object
            }
            RecordingStopped?.Invoke(this, new StoppedEventArgs(error));
        }

        private void ReadBlock(AudioCaptureClient source, byte[] data, int frameBytes)
        {
            IntPtr block = source.GetBuffer(out int frames, out AudioClientBufferFlags flags);
            if (frames == 0)
            {
                return;
            }
            int bytes = Math.Min(frames * frameBytes, data.Length);
            if ((flags & AudioClientBufferFlags.Silent) != 0)
            {
                Array.Clear(data, 0, bytes);
            }
            else
            {
                Marshal.Copy(block, data, 0, bytes);
            }
            source.ReleaseBuffer(frames);
            DataAvailable?.Invoke(this, new WaveInEventArgs(data, bytes));
        }

        public void StopRecording()
        {
            stopping = true;
            ready.Set();
            if (thread != null && thread != Thread.CurrentThread)
            {
                thread.Join();
            }
        }

        public void Dispose()
        {
            StopRecording();
            client.Dispose();
            ready.Dispose();
        }
    }

    /// <summary>Delivers samples in whatever format the exclusive-mode output needs: 16 or 24-bit integer, or 32-bit float.</summary>
    public sealed class DeviceFormatProvider : IWaveProvider
    {
        private readonly ISampleProvider source;
        private readonly int sampleBytes;
        private float[] scratch;

        public DeviceFormatProvider(ISampleProvider source, WaveFormat format)
        {
            this.source = source;
            WaveFormat = format;
            sampleBytes = format.BitsPerSample / 8;
            scratch = new float[format.SampleRate * format.Channels];
        }

        public WaveFormat WaveFormat { get; }

        public int Read(byte[] buffer, int offset, int count)
        {
            int samples = count / sampleBytes;
            if (scratch.Length < samples)
            {
                scratch = new float[samples];
            }
            samples = source.Read(scratch, 0, samples);
            if (sampleBytes == 4)
            {
                Buffer.BlockCopy(scratch, 0, buffer, offset, samples * sampleBytes);
                return samples * sampleBytes;
            }
            int fullScale = sampleBytes == 2 ? short.MaxValue : 0x7FFFFF;
            for (int i = 0, o = offset; i < samples; i++)
            {
                int value = (int)MathF.Round(scratch[i] * fullScale);
                for (int b = 0; b < sampleBytes; b++)
                {
                    buffer[o++] = (byte)(value >> (8 * b));
                }
            }
            return samples * sampleBytes;
        }
    }

    /// <summary>Asks Windows to schedule the current thread as "Pro Audio", so other programs rarely interrupt it.</summary>
    internal static class ProAudioThread
    {
        [ThreadStatic] private static bool entered;

        /// <summary>Cheap to call repeatedly: only the first call on each thread does anything.</summary>
        public static void Enter()
        {
            if (!entered)
            {
                entered = true;
                int taskIndex = 0;
                AvSetMmThreadCharacteristics("Pro Audio", ref taskIndex);   // if refused, the thread just runs normally
            }
        }

        [DllImport("avrt.dll", CharSet = CharSet.Unicode, EntryPoint = "AvSetMmThreadCharacteristicsW")]
        private static extern IntPtr AvSetMmThreadCharacteristics(string taskName, ref int taskIndex);
    }
}
