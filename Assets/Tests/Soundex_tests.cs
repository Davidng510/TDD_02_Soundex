using System;
using NUnit.Framework;
using MXR_NovasGarcia_David;

public class Soundex_tests
{
    private Soundex s;

    [SetUp]
    public void SetUp()
    {
        s = new Soundex();
    }

    [Test]
    public void SoundexSimplePasses()
    {
        Assert.AreEqual(s.Encode("A"), "A000");
        Assert.AreEqual(s.Encode("I"), "I000");
    }

    [Test]
    public void Replace_Consonants_SpecifiedDigits()
    {
        Assert.AreEqual("A100", s.Encode("Ab"));
    }

    [Test]
    public void LimitsLenght_FourCharacters()
    {
        Assert.AreEqual(4, s.Encode("Ab").Length);
    }

    [Test]
    public void ReplacesMultipleConsonants_SpecifiedDigits()
    {
        Assert.AreEqual("A234", s.Encode("Acdl"));
    }

    [Test]
    public void combinesDuplicateEncodings()
    {
        Assert.AreEqual("A123", s.Encode("Abfcgdt"));
    }

    [TestCase("José")]
    [TestCase("Muñoz")]
    [TestCase("Müller")]
    public void HandlesNonAsciiCharacter_ThrowsArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() => s.Encode(name));
    }
    
    [TestCase("Tymczak", ExpectedResult = "T522")]
    [TestCase("Pfister", ExpectedResult = "P236")]
    [TestCase("Honeyman", ExpectedResult = "H555")]
    public string Encode_WordUsingRuleThree_ReturnsExpectedSoundexCode(
        string word)
    {
        return s.Encode(word);
    }
}
