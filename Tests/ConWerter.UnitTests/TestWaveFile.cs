using System.Text;

namespace ConWerter.UnitTests;

/// <summary>
/// Builds small, frame-aligned 16-bit PCM WAV files so the decoder can be tested
/// without relying on external audio fixtures or audio hardware.
/// </summary>
internal static class TestWaveFile
{
    public const int SampleRate = 8000;
    public const int FftLength = 64;
    public const int ToneFrequency = 800;

    /// <summary>
    /// A recording that decodes to morse ".- -... ..." (text "abs").
    /// Durations are expressed in decoder frames; one frame is 64 samples (8 ms).
    /// </summary>
    public static string CreateMorseWave(string directory, string fileName = "morse.wav")
    {
        var samples = new List<short>();

        // ".-" (a)
        AddTone(samples, 4);
        AddSilence(samples, 4);
        AddTone(samples, 12);

        AddSilence(samples, 8); // letter gap

        // "-..." (b)
        AddTone(samples, 12);
        AddSilence(samples, 4);
        AddTone(samples, 4);
        AddSilence(samples, 4);
        AddTone(samples, 4);
        AddSilence(samples, 4);
        AddTone(samples, 4);

        AddSilence(samples, 8); // letter gap

        // "..." (s)
        AddTone(samples, 4);
        AddSilence(samples, 4);
        AddTone(samples, 4);
        AddSilence(samples, 4);
        AddTone(samples, 4);

        return Write(directory, fileName, samples);
    }

    /// <summary>
    /// A recording that decodes to morse ".- / -..." (text "a b"), with a word gap
    /// long enough for the decoder to emit the slash separator.
    /// </summary>
    public static string CreateWordGapWave(string directory, string fileName = "word-gap.wav")
    {
        var samples = new List<short>();

        // ".-" (a)
        AddTone(samples, 4);
        AddSilence(samples, 4);
        AddTone(samples, 12);

        AddSilence(samples, 24); // word gap

        // "-..." (b)
        AddTone(samples, 12);
        AddSilence(samples, 4);
        AddTone(samples, 4);
        AddSilence(samples, 4);
        AddTone(samples, 4);
        AddSilence(samples, 4);
        AddTone(samples, 4);

        return Write(directory, fileName, samples);
    }

    public static string CreateSilentWave(string directory, string fileName = "silence.wav")
        => Write(directory, fileName, new List<short>(new short[FftLength * 4]));

    public static string Write(string directory, string fileName, IReadOnlyCollection<short> samples)
    {
        string path = Path.Combine(directory, fileName);
        const short channels = 1;
        const short bitsPerSample = 16;
        int dataSize = samples.Count * sizeof(short);

        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);

        writer.Write(Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + dataSize);
        writer.Write(Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1); // PCM
        writer.Write(channels);
        writer.Write(SampleRate);
        writer.Write(SampleRate * channels * bitsPerSample / 8);
        writer.Write((short)(channels * bitsPerSample / 8));
        writer.Write(bitsPerSample);
        writer.Write(Encoding.ASCII.GetBytes("data"));
        writer.Write(dataSize);

        foreach (short sample in samples)
        {
            writer.Write(sample);
        }

        return path;
    }

    private static void AddTone(List<short> samples, int frames)
    {
        for (int n = 0; n < frames * FftLength; n++)
        {
            double time = n / (double)SampleRate;
            double value = Math.Sin(2 * Math.PI * ToneFrequency * time) * 0.8;
            samples.Add((short)(value * short.MaxValue));
        }
    }

    private static void AddSilence(List<short> samples, int frames)
        => samples.AddRange(new short[frames * FftLength]);
}
