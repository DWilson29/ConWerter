using ConWerter.Models;

namespace ConWerter.UnitTests;

[TestFixture]
public class MorseAudioDecoderTests
{
    private TempDirectory _temp = null!;

    [SetUp]
    public void SetUp()
    {
        _temp = new TempDirectory();
    }

    [TearDown]
    public void TearDown()
    {
        _temp.Dispose();
    }

    [Test]
    public void Decode_ReconstructsMorseAndTextFromTonePattern()
    {
        string path = TestWaveFile.CreateMorseWave(_temp.Path);

        MorseAudioDecoder.DecodeResult result = MorseAudioDecoder.Decode(path);

        Assert.Multiple(() =>
        {
            Assert.That(result.Morse, Is.EqualTo(".- -... ..."));
            Assert.That(result.Text, Is.EqualTo("abs"));
        });
    }

    [Test]
    public void Decode_WordGap_IsRenderedAsSlashAndSpace()
    {
        string path = TestWaveFile.CreateWordGapWave(_temp.Path);

        MorseAudioDecoder.DecodeResult result = MorseAudioDecoder.Decode(path);

        Assert.Multiple(() =>
        {
            Assert.That(result.Morse, Is.EqualTo(".- / -..."));
            Assert.That(result.Text, Is.EqualTo("a b"));
        });
    }

    [Test]
    public void Decode_OutputCanBeConvertedBackToText()
    {
        string path = TestWaveFile.CreateMorseWave(_temp.Path);

        MorseAudioDecoder.DecodeResult result = MorseAudioDecoder.Decode(path);

        Assert.That(Converter.InvertMorse(result.Morse), Is.EqualTo(result.Text));
    }

    [Test]
    public void Decode_SilentRecording_ReturnsEmptyResult()
    {
        string path = TestWaveFile.CreateSilentWave(_temp.Path);

        MorseAudioDecoder.DecodeResult result = MorseAudioDecoder.Decode(path);

        Assert.Multiple(() =>
        {
            Assert.That(result.Morse, Is.Empty);
            Assert.That(result.Text, Is.Empty);
        });
    }

    [TestCase(0)]
    [TestCase(-64)]
    [TestCase(63)]
    [TestCase(100)]
    public void Decode_NonPowerOfTwoFftLength_ThrowsArgumentException(int fftLength)
    {
        Assert.Throws<ArgumentException>(() => MorseAudioDecoder.Decode("unused.wav", fftLength));
    }

    [Test]
    public void Decode_UnsupportedExtension_ThrowsNotSupportedException()
    {
        string path = Path.Combine(_temp.Path, "recording.ogg");
        File.WriteAllBytes(path, Array.Empty<byte>());

        Assert.Throws<NotSupportedException>(() => MorseAudioDecoder.Decode(path));
    }
}
