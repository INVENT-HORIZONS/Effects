# Audio handoff: from CardCapture to the live effects project

Written 20 December 2026 from the CardCapture source code and from tests on the development PC.

**The new project:** take a musical instrument in through a MIC or LINE-IN port, apply effects, and send the result out through a speaker or LINE-OUT port, live.

**What carries over:** finding devices, reading their formats, capturing, playing and handling unplugged devices. All of that works in CardCapture and is copied in `Source\`.

**What is new:** CardCapture never connects an input to an output. Doing that raises three problems it did not have: delay, mismatched sample rates and feedback. `Source\LivePassthrough.cs` is a small, tested starting point for that connection.

## 1. Setup

| Item | Used in CardCapture |
|---|---|
| Language and UI | C#, Windows Forms |
| Framework | .NET Framework 4.7.2 (old-style project file) |
| Audio library | NAudio 2.2.1, from NuGet |
| Windows audio system | WASAPI (Core Audio), shared mode |

- Build the old-style project with Visual Studio's MSBuild. `dotnet build` fails on it.
- In an old-style project, every new `.cs` file needs its own `<Compile Include>` line in the `.csproj`.

## 2. Files in `Source\`

| File | Purpose |
|---|---|
| `AudioDevices.cs` | Lists inputs and outputs, reads their details, opens them, reports devices being plugged in or removed |
| `SampleConverter.cs` | Turns captured bytes (16, 24 or 32-bit integer, or float) into floats from -1 to +1 |
| `SampleBuffer.cs` | Thread-safe history of recent samples, for drawing a scope or FFT |
| `SpectrumAnalyzer.cs` | FFT in dBFS |
| `WaveTableSource.cs` | Signal generator: a useful test input, and an example of click-free changes while playing |
| `LivePassthrough.cs` | **New.** Input, effect chain, output |

The first five are unchanged copies in the `CardCapture` namespace; the last is in `LiveEffects`. Rename to suit. The displays (`WaveformView`, `SpectrumView`, `WaterfallView`, `StackedSpectrumView`) can also be copied from `C:\Users\Owner\Documents\CLAUDE\MdiApp\CardCapture\CardCapture`. They also need `ScopeTheme.cs`, `FrequencyAxis.cs` and `PixelSurface.cs`.

## 3. Finding devices

Never hard-code a device. The program must work with whatever each PC has.

```csharp
List<AudioDeviceInfo> inputs  = AudioDevices.GetDevices(DeviceKind.Input);
List<AudioDeviceInfo> outputs = AudioDevices.GetDevices(DeviceKind.Output);
AudioDeviceInfo speakers      = AudioDevices.GetDefaultOutput();   // null if there is none
```

Each entry has `Id`, `Name`, `ConnectionType` ("Microphone", "Line In", "Speakers"...), `Channels` and `SampleRate`.

- **Save the `Id`, not the name.** Two devices can have the same name, and on this PC two do.
- **0 means unknown** for `Channels` and `SampleRate`. It happens when another program has exclusive use of the device.
- **Only active devices are listed.** An unplugged jack does not appear. `GetAllDeviceDetails` lists unplugged and disabled ones too.

To notice devices being plugged in or removed:

```csharp
AudioDevices.DevicesChanged += (s, e) => BeginInvoke((Action)RefreshLists);   // raised on a background thread
AudioDevices.StartWatching();      // once at startup
AudioDevices.StopWatching();       // once at shutdown
```

## 4. Sample rate and channels

In shared mode every device has a **mix format**: the rate and channel count Windows is running it at.

```csharp
using (MMDevice device = AudioDevices.OpenDevice(id))
{
    WaveFormat mix = device.AudioClient.MixFormat;    // SampleRate, Channels, BitsPerSample
}
```

Do not assume 48,000 Hz or stereo. On this PC, on the day of writing:

| Device | Mix format | Shared-mode period | Exclusive-mode minimum |
|---|---|---|---|
| Microphone (High Definition Audio Device) | 44,100 Hz, stereo | 10.2 ms | 2.9 ms |
| DELL S2817Q (NVIDIA), two of these | 48,000 Hz, stereo | 10 ms | 3 ms |

**The input and output rates differ.** Passing samples straight across would play everything about 9% sharp and fast, and the queue between the devices would keep running dry. The fix is to ask for the capture at the output's rate, and Windows converts it:

```csharp
capture.WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(outputRate, inputChannels);   // before StartRecording
```

This was tested from the 44,100 Hz microphone to a 48,000 Hz output.

## 5. Capturing

From `frmInputDevice.cs`:

```csharp
mmDevice = AudioDevices.OpenDevice(device.Id);
capture  = new WasapiCapture(mmDevice, true, 50);     // true = event-driven, 50 ms buffer
converter = new SampleConverter(capture.WaveFormat);
buffer    = new SampleBuffer(capture.WaveFormat.Channels, capacity);
capture.DataAvailable    += Capture_DataAvailable;
capture.RecordingStopped += Capture_RecordingStopped;
capture.StartRecording();

private void Capture_DataAvailable(object sender, WaveInEventArgs e)     // audio thread
{
    int count = converter.Convert(e.Buffer, e.BytesRecorded, ref convertScratch);
    buffer.Write(convertScratch, count);
}
```

- **Use event-driven mode.** Audio then arrives about every 10 ms. Without it, it came in 50 ms lumps and the rolling display was jerky.
- **Samples are interleaved:** left, right, left, right.
- **To stop:** unhook the events, then dispose the capture, then the device.

## 6. Playing

From `frmOutputDevice.cs`:

```csharp
mmDevice = AudioDevices.OpenDevice(device.Id);
output   = new WasapiOut(mmDevice, AudioClientShareMode.Shared, true, 100);   // 100 ms buffer
output.PlaybackStopped += Output_PlaybackStopped;
output.Init(new SampleToWaveProvider(source));    // source implements ISampleProvider
output.Play();
```

Windows calls `source.Read(buffer, offset, count)` on an audio thread whenever it needs more sound.

- **Build the source at the output's own rate and channel count**, from its mix format.
- **Always fill the whole request**, with silence if necessary. Returning 0 ends playback.
- CardCapture's 100 ms buffer suits a generator. It is too slow for live playing.

## 7. Threads

Capture, playback and the window each run on their own thread.

- **Window to audio:** build a new settings object, then swap it in with one reference write (`Volatile.Write`). Never edit an object the audio thread is using. `WaveTableSource` does this.
- **Audio to window:** use `BeginInvoke`, and check `IsDisposed` and `IsHandleCreated` first.
- **Inside an effect:** no memory allocation, files, window updates or waiting. Allocate delay lines and the like beforehand.
- **Glide, don't jump.** Change levels over about 20 ms to avoid clicks.

`RecordingStopped` and `PlaybackStopped` also fire when a device is unplugged, with `e.Exception` set. Treat that as normal: clean up and tell the user.

## 8. The new part: live input to output

```csharp
var live = new LivePassthrough(inputId, outputId, bufferMs: 20, queueMs: 10);
live.Queue.Effects = new IAudioEffect[] { new MyEffect() };
live.Stopped += (s, e) => BeginInvoke((Action)HandleStopped);
live.Start();
live.Queue.Gain = 0.5f;        // starts at 0 on purpose
```

An effect changes a block of samples in place:

```csharp
public sealed class SoftClip : IAudioEffect            // simple overdrive
{
    public volatile float Drive = 4f;
    public void Process(float[] buffer, int offset, int frames, int channels, int sampleRate)
    {
        float drive = Drive;
        for (int i = offset; i < offset + frames * channels; i++)
            buffer[i] = (float)Math.Tanh(buffer[i] * drive);
    }
}
```

The effect receives audio in the output's channel layout. A mono input is sent to both left and right.

**Two clocks.** Separate devices never run at exactly the same speed, so the queue between them slowly fills or empties. The starter code handles that crudely: it drops audio if the queue gets too long and plays silence if it runs dry, and counts both in `Overruns` and `Underruns`. Each one may be heard as a small click. One interface used for both input and output normally avoids the problem. Otherwise the proper cure is a resampler that continuously adjusts its rate.

### Dropouts measured on this PC

Microphone to DELL output, shared mode, 6 seconds each after settling, output silenced:

| Buffer setting | Queue setting | Average held in queue | Ran dry | Overfilled |
|---|---|---|---|---|
| 100 ms | 20 ms | 20 ms | 0 | 0 |
| **20 ms** | **10 ms** | 18 ms | 0 | 0 |
| 10 ms | 5 ms | 11 ms | 1 | 0 |
| 10 ms | 0 ms | 10 ms | 15 | 5 |

## 9. Delay: the main risk

A player hears the delay between picking a note and hearing it. As a rule of thumb, under about 10 ms goes unnoticed, and by 20 to 30 ms it gets in the way.

**Estimated delay with the 20 ms setting is around 50 ms**, before any delay in the hardware:

| Stage | Estimate |
|---|---|
| Collecting a block of input | 10 ms |
| Queue (measured) | 18 ms |
| Output buffer | about 22 ms |

Asking for a 10 ms output buffer did not help: Windows still gave 22 ms (1,056 samples). So shared mode is fine for developing effects, but probably too slow for playing through.

| Option | Expected result | Trade-off |
|---|---|---|
| Shared mode (now) | About 50 ms | Works on everything; other programs can still play sound |
| WASAPI exclusive mode | Much lower: this PC's devices report 3 ms minimums | No other program can use the device. Needs an exact format: the DELL output accepted only 48,000 Hz, 16-bit, stereo of those tried |
| ASIO with a USB audio interface | Usually the lowest | Needs the interface and its driver. None is installed on this PC. NAudio has `AsioOut` |

**Suggestion:** keep the effects separate from the device code, as `IAudioEffect` does. Moving to exclusive mode or ASIO then leaves the effects untouched.

## 10. Connecting instruments

- **Electric guitar or bass with passive pickups:** these need a high-impedance (Hi-Z or "instrument") input, around 1 megohm. Plugged straight into LINE-IN they sound weak and dull. Use an interface with an instrument input, a preamp or a DI box.
- **MIC jacks** usually carry a small supply voltage for microphones, and often mix to mono. Prefer LINE-IN for keyboards, preamps and pedals.
- **Turn off Windows' microphone "enhancements"** (noise suppression, echo cancellation, automatic gain). They are designed for speech and will damage music.
- **Feedback:** a microphone near live speakers will howl. Start at zero volume, use headphones, and keep a mute button within reach.
- **HDMI monitor speakers** may add delay of their own. Use a headphone or line output for playing.

## 11. Testing

- Test effects without hardware: feed a known signal through `Process` and check the numbers.
- `WaveTableSource` makes a steady test tone with no instrument attached.
- For tests with real devices, leave `Gain` at 0 so nothing is heard.
- `WasapiLoopbackCapture` records what an output is playing, but it also picks up any other program using that output.
- A running program locks its `.exe`. Stop debugging before rebuilding.

## 12. Proven and not proven

**Working in CardCapture:** finding devices, plug and unplug handling, capture, playback, changing settings while playing.

**Tested for this report:** `LivePassthrough.cs` ran the microphone through to the output, including the 44,100 to 48,000 Hz conversion. Its channel mapping, gain and queue limits passed separate checks.

**Not tested:**
- Nobody has listened to it. The output was silenced throughout.
- The total delay is an estimate. Measure it with a cable from output to input.
- No real instrument, exclusive mode, ASIO, or run longer than a few seconds.
- The `SoftClip` example was compiled, but not listened to.

## 13. Decisions for the new project

1. Which instruments, and how will each connect?
2. Is this for playing live, or is some delay acceptable? Live playing points to ASIO or exclusive mode.
3. Which effects come first? Gain, overdrive, delay and tremolo are easy. Reverb and pitch shifting are harder.
4. One instrument at a time, or several mixed together?
