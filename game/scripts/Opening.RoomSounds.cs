#nullable enable
using System;
using Godot;

namespace ManiacMansionReimagined;

public partial class Opening
{
    private AudioStreamPlayer _staticNoise = null!;
    private AudioStreamPlayer _signal = null!;
    private AudioStreamPlayer _dialTone = null!;
    private AudioStreamPlayer _glass = null!;
    private AudioStreamPlayer _crash = null!;

    private void SetupRoomSounds()
    {
        _staticNoise = Sound("RadioNoise", 3, true, (_, noise) => .13 * noise);
        _signal = Sound("RadioSignal", .33, false, (t, _) => .18 * Math.Sin(Math.Tau * 1150 * t));
        _dialTone = Sound("DialTone", 1, true,
            (t, _) => .10 * (Math.Sin(Math.Tau * 350 * t) + Math.Sin(Math.Tau * 440 * t)));
        _glass = Sound("GlassBreak", .86, false, (t, noise) =>
            (.36 * noise + .23 * Math.Sin(Math.Tau * 2857 * t)) * Math.Exp(-6 * t)
            + .12 * noise * Math.Exp(-24 * Math.Abs(t - .23)));
        _crash = Sound("ChandelierCrash", 1.15, false, (t, noise) =>
            (.48 * noise + .27 * Math.Sin(Math.Tau * 108 * t)) * Math.Exp(-5 * t)
            + .18 * Math.Sin(Math.Tau * 1945 * t) * Math.Exp(-13 * Math.Abs(t - .28)));
    }

    // Short, non-musical effects. PCM generated once per scene, no imported source files.
    private AudioStreamPlayer Sound(string name, double duration, bool loop, Func<double, double, double> sample)
    {
        const int rate = 22050;
        int frames = (int)Math.Round(rate * duration);
        var pcm = new byte[frames * 2];
        var random = new Random(305);
        for (int i = 0; i < frames; i++)
        {
            double envelope = loop ? 1 : Math.Min(1, Math.Min(i, frames - 1 - i) / 85.0);
            short value = (short)(sample((double)i / rate, random.NextDouble() * 2 - 1) * envelope * short.MaxValue);
            pcm[2 * i] = (byte)value;
            pcm[2 * i + 1] = (byte)(value >> 8);
        }
        var sound = new AudioStreamPlayer
        {
            Name = name,
            Stream = new AudioStreamWav
            {
                Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = rate, Data = pcm,
                LoopMode = loop ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled,
                LoopEnd = frames
            }
        };
        AddChild(sound);
        return sound;
    }

    private void SyncRadio()
    {
        if (_lounge.Visible && _loungeState.RadioOn)
        {
            if (!_staticNoise.Playing) _staticNoise.Play();
        }
        else
        {
            _staticNoise.Stop();
            _signal.Stop();
        }
        if (!_lounge.Visible)
        {
            _glass.Stop();
            _crash.Stop();
        }
    }

    private void HangUp() => _dialTone?.Stop();
}
