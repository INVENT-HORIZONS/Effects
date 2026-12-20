# PC Card Audio Effects

A Windows program that takes live sound from a LINE-IN, microphone or USB audio input, adds effects, and plays the result through the speakers or any other output. It is meant for playing an instrument, such as a keyboard, through your PC.

Written in C# with Windows Forms, .NET 10 and [NAudio](https://github.com/naudio/NAudio) 2.2.1.

## Effects

Each effect has its own tab. Tabs only show the controls: every effect that is enabled is heard, in this order.

1. **Autopan** moves the sound between the left and right speakers. Controls: rate, depth and waveform.
2. **Chorus** thickens the sound with up to four slightly detuned copies. Controls: rate, depth, delay, width, mix, feedback, voices and waveform.
3. **Phaser** sweeps a set of notches through the sound, with a live graph of its frequency response. Controls: rate, depth, sweep range, feedback, mix, stereo, 2 to 12 stages, waveform and two presets.
4. **Flanger** mixes the sound with a copy a few milliseconds late and sweeps the gap, for a jet-plane whoosh, with a live graph. Controls: rate, depth, delay, mix, feedback, stereo, through-zero mode, vintage tone, waveform and three presets.
5. **Echo** repeats the sound. Controls: delay time (with tap tempo), feedback, mix, tone, and centred or ping-pong repeats.
6. **Reverb** places the sound in a room, using a feedback delay network. Controls: pre-delay, decay, size, damping, diffusion, early reflections, low and high cut, modulation, width, mix, freeze and four presets.
7. **Stereo Width** plays one side a few milliseconds late (the Haas effect). Controls: delay, delayed side and its level, with a check of what would be lost in mono.

## Build and run

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download), or a version of Visual Studio that supports .NET 10.

Open `Effects/Effects.slnx` in Visual Studio and press F5, or run:

```
dotnet run --project Effects/Effects/Effects.csproj
```

## Using it

1. Choose your devices in **Audio > Configure Input/Output**.
2. Click **Start**. The input level bars should move when you play.
3. Tick **Enabled** on an effect's tab.
4. Raise the volume slowly. It always starts at zero, because a microphone near live speakers can howl.

## Reducing the delay

- In the device window, turn on **Exclusive mode** and set the buffer to 5 ms. Other programs cannot use those devices while it is running.
- If you hear clicks, or the Dropouts count keeps rising, use a larger buffer.
- One audio interface for both input and output usually works better than two separate devices.
- Monitor speakers connected by HDMI or DisplayPort may add a delay of their own. Headphones or a line output are better for playing.

## Folders

- `Effects/` is the program.
- `AudioHandoff/` holds the design notes and original audio code that it grew from.
