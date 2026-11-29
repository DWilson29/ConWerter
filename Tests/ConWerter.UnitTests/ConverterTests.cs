using ConWerter.Models;

namespace ConWerter.UnitTests;

[TestFixture]
public class ConverterTests
{
    [TestCase('a', ".-")]
    [TestCase('b', "-...")]
    [TestCase('z', "--..")]
    [TestCase('0', "-----")]
    [TestCase('9', "----.")]
    [TestCase('.', ".-.-.-")]
    [TestCase(',', "--..--")]
    [TestCase('?', "..--..")]
    [TestCase('@', ".--.-.")]
    [TestCase('ä', ".-.-")]
    [TestCase('Ä', ".-.-")]
    [TestCase('ñ', "--.--")]
    [TestCase('А', ".-")]
    [TestCase('я', ".-.-")]
    [TestCase('ア', "--.--")]
    public void CharToMorseCode_ReturnsExpectedCode(char input, string expected)
    {
        Assert.That(Converter.CharToMorseCode(input), Is.EqualTo(expected));
    }

    [Test]
    public void CharToMorseCode_AcceptsUpperCaseLatinLetters()
    {
        Assert.That(Converter.CharToMorseCode('A'), Is.EqualTo(".-"));
        Assert.That(Converter.CharToMorseCode('S'), Is.EqualTo("..."));
        Assert.That(Converter.CharToMorseCode('O'), Is.EqualTo("---"));
    }

    [Test]
    public void CharToMorseCode_UnknownCharacter_ReturnsEmptyString()
    {
        Assert.That(Converter.CharToMorseCode('€'), Is.Empty);
        Assert.That(Converter.CharToMorseCode(' '), Is.Empty);
    }

    [TestCase(".-", 'a')]
    [TestCase("-...", 'b')]
    [TestCase("...", 's')]
    [TestCase("-----", '0')]
    [TestCase("........", '⌀')]
    [TestCase(".-.-", 'Ä')]
    [TestCase("-...-", '=')]
    public void MorseToChar_ReturnsExpectedCharacter(string code, char expected)
    {
        Assert.That(Converter.MorseToChar(code), Is.EqualTo(expected));
    }

    [TestCase("")]
    [TestCase("not-morse")]
    [TestCase("...---...")]
    public void MorseToChar_UnknownCode_ReturnsNull(string code)
    {
        Assert.That(Converter.MorseToChar(code), Is.Null);
    }

    [TestCase(".- -...", "ab")]
    [TestCase(".... . .-.. .-.. ---", "hello")]
    [TestCase("... --- ...", "sos")]
    [TestCase(".- / -...", "a b")]
    [TestCase(".- / / -...", "a b")]
    [TestCase(".-  -...", "ab")]
    [TestCase(".- ?", "a?")]
    [TestCase("", "")]
    [TestCase("   ", "")]
    [TestCase("/", "")]
    public void InvertMorse_ReturnsExpectedPhrase(string morse, string expected)
    {
        Assert.That(Converter.InvertMorse(morse), Is.EqualTo(expected));
    }

    [Test]
    public void InvertMorse_DoesNotDuplicateCharactersWhenCodesAreShared()
    {
        // Several alphabets map ".-" to their own "a"; only one character must be emitted.
        string result = Converter.InvertMorse(".-");

        Assert.That(result, Is.EqualTo("a"));
        Assert.That(result, Has.Length.EqualTo(1));
    }
}
