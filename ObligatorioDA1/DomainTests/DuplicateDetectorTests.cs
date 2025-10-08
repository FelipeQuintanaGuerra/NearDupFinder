using Domain;

namespace DomainTests;

[TestClass]
public class DuplicateDetectorTests
{
    private DuplicateDetector _detector;
    
    [TestInitialize]
    public void Setup()
    {
        _detector = new DuplicateDetector();
    }
    [TestMethod]
    public void RemoveAccentsRemovesAccentedCharacters()
    {
        var input = "canción";
        var result = _detector.RemoveAccents(input);
        Assert.AreEqual("cancion", result);
    }
    
    [TestMethod]
    public void NormalizeLowercasesAndRemoveAccents()
    {
        var input = "ÁrBol";
        var result = _detector.Normalize(input);
        Assert.AreEqual("arbol", result);
    }

    [TestMethod]
    public void NormalizeTrimsExtraSpaces()
    {
        var input = "   Casa  ";
        var result = _detector.Normalize(input);
        Assert.AreEqual("casa", result);
    }

}