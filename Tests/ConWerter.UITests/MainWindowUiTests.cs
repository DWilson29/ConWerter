using Avalonia.Controls;
using Avalonia.Headless.NUnit;
using Avalonia.Threading;
using ConWerter.ViewModels;
using ConWerter.Views;

namespace ConWerter.UITests;

[TestFixture]
public class MainWindowUiTests
{
    private static MainWindow ShowWindow(out MainWindowViewModel viewModel)
    {
        viewModel = new MainWindowViewModel();
        var window = new MainWindow
        {
            DataContext = viewModel,
            Width = 800,
            Height = 600,
        };

        window.Show();
        Pump();
        window.UpdateLayout();
        return window;
    }

    private static void Pump() => Dispatcher.UIThread.RunJobs();

    [AvaloniaTest]
    public void Window_ShowsAllThreeTabs()
    {
        var window = ShowWindow(out _);

        var tabControl = window.FindControl<TabControl>("MainTabs");
        Assert.That(tabControl, Is.Not.Null);
        var headers = tabControl!.Items.OfType<TabItem>()
            .Select(tab => tab.Header?.ToString())
            .ToArray();

        Assert.That(headers, Is.EqualTo(new[] { "Phrase to CW", "CW to Phrase", "Audio to CW" }));
        window.Close();
    }

    [AvaloniaTest]
    public void PhraseInput_UpdatesViewModel()
    {
        var window = ShowWindow(out var viewModel);
        var input = window.FindControl<TextBox>("PhraseInput");

        Assert.That(input, Is.Not.Null);
        input!.Text = "hello";
        Pump();

        Assert.That(viewModel.Phrase, Is.EqualTo("hello"));
        window.Close();
    }

    [AvaloniaTest]
    public void CwInput_UpdatesViewModel()
    {
        var window = ShowWindow(out var viewModel);
        var input = window.FindControl<TextBox>("CwInput");

        Assert.That(input, Is.Not.Null);
        input!.Text = ".-";
        Pump();

        Assert.That(viewModel.Cw, Is.EqualTo(".-"));
        window.Close();
    }

    [AvaloniaTest]
    public void ConvertButton_ConvertsTypedMorseAndUpdatesOutput()
    {
        var window = ShowWindow(out var viewModel);
        var input = window.FindControl<TextBox>("CwInput");
        Assert.That(input, Is.Not.Null);
        input!.Text = ".... . .-.. .-.. ---";

        var button = window.FindControl<Button>("ConvertButton");
        Assert.That(button, Is.Not.Null);
        Assert.That(button!.Command, Is.Not.Null);

        button.Command!.Execute(button.CommandParameter);
        Pump();

        var output = window.FindControl<TextBlock>("PhraseOutput");
        Assert.Multiple(() =>
        {
            Assert.That(viewModel.PhraseOutput, Is.EqualTo("hello"));
            Assert.That(output, Is.Not.Null);
            Assert.That(output!.Text, Is.EqualTo("hello"));
        });
        window.Close();
    }

    [AvaloniaTest]
    public void FftSlider_UpdatesDisplayedLength()
    {
        var window = ShowWindow(out var viewModel);
        var tabControl = window.FindControl<TabControl>("MainTabs");
        Assert.That(tabControl, Is.Not.Null);
        tabControl!.SelectedIndex = 2;
        Pump();
        window.UpdateLayout();

        var slider = window.FindControl<Slider>("FftLengthSlider");
        var label = window.FindControl<TextBlock>("FftLengthLabel");
        Assert.Multiple(() =>
        {
            Assert.That(slider, Is.Not.Null);
            Assert.That(label, Is.Not.Null);
        });

        slider!.Value = 0;
        Pump();

        Assert.Multiple(() =>
        {
            Assert.That(viewModel.FftLength, Is.EqualTo(16));
            Assert.That(label!.Text, Is.EqualTo("FFT Length: 16"));
        });
        window.Close();
    }

    [AvaloniaTest]
    public void AudioTab_HasUploadButtonAndOutputPanels()
    {
        var window = ShowWindow(out _);
        var tabControl = window.FindControl<TabControl>("MainTabs");
        Assert.That(tabControl, Is.Not.Null);
        tabControl!.SelectedIndex = 2;
        Pump();
        window.UpdateLayout();

        var uploadButton = window.FindControl<Button>("UploadAudioButton");
        Assert.That(uploadButton, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(uploadButton!.IsEnabled, Is.True);
            Assert.That(window.FindControl<TextBlock>("AudioMorseOutput"), Is.Not.Null);
            Assert.That(window.FindControl<TextBlock>("AudioTextOutput"), Is.Not.Null);
        });
        window.Close();
    }
}
