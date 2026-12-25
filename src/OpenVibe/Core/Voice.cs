using System.IO;
using System.Speech.AudioFormat;
using System.Speech.Synthesis;

namespace OpenVibe.Core;

/// <summary>Makes spoken lines with the Windows voices.</summary>
public static class Voice
{
    const int Rate = 22050;

    public static string List()
    {
        using var s = new SpeechSynthesizer();
        var v = s.GetInstalledVoices().Where(x => x.Enabled).Select(x => $"{x.VoiceInfo.Name} ({x.VoiceInfo.Culture?.Name}, {x.VoiceInfo.Gender})").ToList();
        return v.Count == 0 ? "No voices are installed in Windows." : string.Join("\n", v);
    }

    public static string Create(string wavPath, string text, string? voice, int speed, bool stereoPair)
    {
        using var s = new SpeechSynthesizer();
        if (!string.IsNullOrEmpty(voice))
            try { s.SelectVoice(voice); } catch (ArgumentException) { throw new ToolError("Voice not found. Available:\n" + List()); }
        s.Rate = Math.Clamp(speed, -10, 10);
        using var ms = new MemoryStream();
        s.SetOutputToAudioStream(ms, new SpeechAudioFormatInfo(Rate, AudioBitsPerSample.Sixteen, AudioChannel.Mono));
        s.Speak(text);
        s.SetOutputToNull();
        var b = ms.ToArray();
        var pcm = new short[b.Length / 2];
        Buffer.BlockCopy(b, 0, pcm, 0, pcm.Length * 2);
        int a = Array.FindIndex(pcm, x => Math.Abs((int)x) > 300), z = Array.FindLastIndex(pcm, x => Math.Abs((int)x) > 300);
        if (a < 0) throw new ToolError("The voice made no sound: change the text or the voice.");
        pcm = pcm[Math.Max(0, a - 200)..Math.Min(pcm.Length, z + 1500)];
        var gain = 30000.0 / pcm.Max(x => Math.Abs((int)x));
        for (var i = 0; i < pcm.Length; i++) pcm[i] = (short)(pcm[i] * gain);

        Directory.CreateDirectory(Path.GetDirectoryName(wavPath)!);
        var stem = Path.Combine(Path.GetDirectoryName(wavPath)!, Path.GetFileNameWithoutExtension(wavPath));
        Write(wavPath, pcm, 1);
        if (stereoPair)
            for (var ch = 0; ch < 2; ch++)
            {
                var st = new short[pcm.Length * 2];
                for (var i = 0; i < pcm.Length; i++) st[i * 2 + ch] = pcm[i];
                Write(stem + (ch == 0 ? "_l.wav" : "_r.wav"), st, 2);
            }
        // One digit 0-9 every 40 ms, used to move the mouth.
        const int step = Rate / 25;
        var env = string.Concat(pcm.Chunk(step).Select(c => Math.Min(9, (int)(Math.Sqrt(c.Average(x => (double)x * x)) / 1100))));
        return $"Created {Path.GetFileName(wavPath)}{(stereoPair ? " plus the _l and _r pair" : "")}. Length {pcm.Length * 1000 / Rate} ms. Loudness every 40 ms (0-9): {env}";
    }

    static void Write(string file, short[] pcm, short channels)
    {
        using var w = new BinaryWriter(File.Create(file));
        var n = pcm.Length * 2;
        w.Write("RIFF"u8); w.Write(36 + n); w.Write("WAVEfmt "u8); w.Write(16); w.Write((short)1); w.Write(channels);
        w.Write(Rate); w.Write(Rate * channels * 2); w.Write((short)(channels * 2)); w.Write((short)16); w.Write("data"u8); w.Write(n);
        foreach (var x in pcm) w.Write(x);
    }
}
