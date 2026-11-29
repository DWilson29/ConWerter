using ConWerter.ViewModels;

namespace ConWerter.UnitTests;

[TestFixture]
public class ViewLocatorTests
{
    private readonly ViewLocator _locator = new();

    [Test]
    public void Match_ViewModelBase_ReturnsTrue()
    {
        Assert.That(_locator.Match(new MainWindowViewModel()), Is.True);
    }

    [Test]
    public void Match_NonViewModel_ReturnsFalse()
    {
        Assert.That(_locator.Match("not a view model"), Is.False);
        Assert.That(_locator.Match(null), Is.False);
    }

    [Test]
    public void Build_Null_ReturnsNull()
    {
        Assert.That(_locator.Build(null), Is.Null);
    }
}
