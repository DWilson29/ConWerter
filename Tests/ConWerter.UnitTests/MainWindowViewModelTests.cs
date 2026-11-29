using ConWerter.Models;
using ConWerter.ViewModels;

namespace ConWerter.UnitTests;

[TestFixture]
public class MainWindowViewModelTests
{
    [Test]
    public void FftLengthOptions_AreTheSupportedPowersOfTwo()
    {
        Assert.That(
            MainWindowViewModel.FftLengthOptions,
            Is.EqualTo(new[] { 16, 32, 64, 128, 256, 512, 1024, 2048, 4096 }));
    }

    [Test]
    public void FftLength_DefaultsToDecoderDefault()
    {
        var vm = new MainWindowViewModel();

        Assert.Multiple(() =>
        {
            Assert.That(vm.FftLength, Is.EqualTo(MorseAudioDecoder.DefaultFftLength));
            Assert.That(vm.FftLengthIndex, Is.EqualTo(2));
        });
    }

    [Test]
    public void ChangingFftLengthIndex_RaisesFftLengthPropertyChanged()
    {
        var vm = new MainWindowViewModel();
        var changedProperties = new List<string?>();
        vm.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);

        vm.FftLengthIndex = 0;

        Assert.Multiple(() =>
        {
            Assert.That(vm.FftLength, Is.EqualTo(16));
            Assert.That(changedProperties, Does.Contain(nameof(MainWindowViewModel.FftLengthIndex)));
            Assert.That(changedProperties, Does.Contain(nameof(MainWindowViewModel.FftLength)));
        });
    }

    [Test]
    public void IsNotProcessingAudio_IsInverseOfIsProcessingAudio()
    {
        var vm = new MainWindowViewModel();
        var changedProperties = new List<string?>();
        vm.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);

        Assert.That(vm.IsNotProcessingAudio, Is.True);

        vm.IsProcessingAudio = true;

        Assert.Multiple(() =>
        {
            Assert.That(vm.IsNotProcessingAudio, Is.False);
            Assert.That(changedProperties, Does.Contain(nameof(MainWindowViewModel.IsProcessingAudio)));
            Assert.That(changedProperties, Does.Contain(nameof(MainWindowViewModel.IsNotProcessingAudio)));
        });
    }

    [Test]
    public async Task ConvertCwCommand_ConvertsMorseToPhrase()
    {
        var vm = new MainWindowViewModel { Cw = ".... . .-.. .-.. ---" };

        await vm.ConvertCwCommand.ExecuteAsync(null);

        Assert.That(vm.PhraseOutput, Is.EqualTo("hello"));
    }

    [Test]
    public async Task ConvertCwCommand_WithNoInput_LeavesOutputUnchanged()
    {
        var vm = new MainWindowViewModel { PhraseOutput = "unchanged" };

        await vm.ConvertCwCommand.ExecuteAsync(null);

        Assert.That(vm.PhraseOutput, Is.EqualTo("unchanged"));
    }

    [Test]
    public void PlaySound_WhenAlreadyPlaying_DoesNotChangeOutput()
    {
        var vm = new MainWindowViewModel { CwOutput = "existing" };
        Converter.isPlaying = true;

        try
        {
            vm.PlaySound("sos");
        }
        finally
        {
            Converter.isPlaying = false;
        }

        Assert.That(vm.CwOutput, Is.EqualTo("existing"));
    }

    [Test]
    public async Task LoadAndConvertAudioFileAsync_ValidRecording_PopulatesOutputs()
    {
        using var temp = new TempDirectory();
        string path = TestWaveFile.CreateMorseWave(temp.Path, "sample.wav");
        var vm = new MainWindowViewModel();

        await vm.LoadAndConvertAudioFileAsync(path);

        Assert.Multiple(() =>
        {
            Assert.That(vm.SelectedAudioFilePath, Is.EqualTo(path));
            Assert.That(vm.AudioMorseOutput, Is.EqualTo(".- -... ..."));
            Assert.That(vm.AudioTextOutput, Is.EqualTo("abs"));
            Assert.That(vm.AudioStatus, Is.EqualTo("Converted sample.wav"));
            Assert.That(vm.IsProcessingAudio, Is.False);
        });
    }

    [Test]
    public async Task LoadAndConvertAudioFileAsync_UnsupportedFile_ReportsError()
    {
        using var temp = new TempDirectory();
        string path = Path.Combine(temp.Path, "sample.ogg");
        await File.WriteAllBytesAsync(path, Array.Empty<byte>());
        var vm = new MainWindowViewModel();

        await vm.LoadAndConvertAudioFileAsync(path);

        Assert.Multiple(() =>
        {
            Assert.That(vm.AudioStatus, Does.StartWith("Error:"));
            Assert.That(vm.AudioMorseOutput, Is.Empty);
            Assert.That(vm.AudioTextOutput, Is.Empty);
            Assert.That(vm.IsProcessingAudio, Is.False);
        });
    }

    [Test]
    public async Task LoadAndConvertAudioFileAsync_WhenAlreadyProcessing_IgnoresNewFile()
    {
        var vm = new MainWindowViewModel
        {
            IsProcessingAudio = true,
            SelectedAudioFilePath = "original.wav"
        };

        await vm.LoadAndConvertAudioFileAsync("ignored.wav");

        Assert.That(vm.SelectedAudioFilePath, Is.EqualTo("original.wav"));
    }
}
