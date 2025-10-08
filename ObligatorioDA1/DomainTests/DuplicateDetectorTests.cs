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
    public void RemoveAccents_ShouldRemoveAccentedCharacters()
    {
        var input = "canción";
        var result = _detector.RemoveAccents(input);
        Assert.AreEqual("cancion", result);
    }

}