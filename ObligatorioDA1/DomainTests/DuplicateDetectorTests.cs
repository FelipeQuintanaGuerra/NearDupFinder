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
    [TestMethod]
    public void TokenizeReturnsAListOfStrings()
    {
        var input = "perro de cuatro patas";
        List<string> lista = new List<string> { "perro", "de", "cuatro", "patas" };
        var result = _detector.Tokenize(input);
        CollectionAssert.AreEqual(lista, result);
    }
    
    [TestMethod]
    public void TokenizeIgnoresWordsOfLength1()
    {
        var input = "Voy a China";
        List<string> lista = new List<string> { "Voy", "China"};
        var result = _detector.Tokenize(input);
        CollectionAssert.AreEqual(lista, result);
    }

    [TestMethod]
    public void AreEqualReturnsCorrectValues()
    {
        string a = "hola";
        string b = "hola";
        string c = "chau";
        Assert.IsTrue(_detector.AreEqual(a, b));
        Assert.IsFalse(_detector.AreEqual(a, c));
    }

    [TestMethod]
    public void JaccardReturnsCorrectValues()
    {
        IEnumerable<string> a = new List<string> {"a", "b", "c"};
        IEnumerable<string> b = new List<string> {"a", "b"};
        IEnumerable<string> c = new List<string> {"a"};
        IEnumerable<string> d = new List<string> {"x", "y"};

        Assert.AreEqual(_detector.Jaccard(a, a), 1.00);
        Assert.AreEqual(_detector.Jaccard(a, b), 0.67);
        Assert.AreEqual(_detector.Jaccard(a, c), 0.33);
        Assert.AreEqual(_detector.Jaccard(a, d), 0.00);
    }
    
}