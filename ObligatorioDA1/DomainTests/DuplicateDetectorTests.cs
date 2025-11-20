using System.Reflection;
using Domain;

namespace DomainTests;

[TestClass]
public class DuplicateDetectorTests
{
    private DuplicateDetector _detector;
    private Catalog Catalog1 = new Catalog("title", "description");
    private User _user;
    
    [TestInitialize]
    public void OnInitialize()
    {
        _user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000,1,1), "Password123@", 0);
        _detector = new DuplicateDetector();
    }

    [TestMethod]
    public void RemoveAccentsRemovesAccentedCharacters()
    {
        var input = "canción";
        var result = DuplicateDetector.RemoveAccents(input);
        Assert.AreEqual("cancion", result);
    }
    
    [TestMethod]
    public void NormalizeLowercasesAndRemoveAccents()
    {
        var input = "ÁrBol";
        var result = DuplicateDetector.Normalize(input);
        Assert.AreEqual("arbol", result);
    }

    [TestMethod]
    public void NormalizeTrimsExtraSpaces()
    {
        var input = "   Casa  ";
        var result = DuplicateDetector.Normalize(input);
        Assert.AreEqual("casa", result);
    }
    [TestMethod]
    public void TokenizeReturnsAListOfStrings()
    {
        var input = "perro de cuatro patas";
        List<string> lista = new List<string> { "perro", "cuatro", "patas" };
        var expected = lista.Select(DuplicateDetector.Stem).ToList();
        var result = DuplicateDetector.Tokenize(input);
        CollectionAssert.AreEqual(expected, result);
    }
    
    [TestMethod]
    public void TokenizeIgnoresWordsOfLength1()
    {
        var input = "Voy a China";
        List<string> lista = new List<string> { "voy", "china"};
        var expected = lista.Select(DuplicateDetector.Stem).ToList();
        var result = DuplicateDetector.Tokenize(input);
        CollectionAssert.AreEqual(expected, result);
    }

    [TestMethod]
    public void AreEqualReturnsCorrectValues()
    {
        string a = "hola";
        string b = "hola";
        string c = "chau";
        Assert.IsTrue(DuplicateDetector.AreEqual(a, b));
        Assert.IsFalse(DuplicateDetector.AreEqual(a, c));
    }

    [TestMethod]
    public void JaccardReturnsCorrectValues()
    {
        IEnumerable<string> a = new List<string> {"a", "b", "c"};
        IEnumerable<string> b = new List<string> {"a", "b"};
        IEnumerable<string> c = new List<string> {"a"};
        IEnumerable<string> d = new List<string> {"x", "y"};

        Assert.AreEqual(DuplicateDetector.Jaccard(a, a), 1.00);
        Assert.AreEqual(DuplicateDetector.Jaccard(a, b), 0.67);
        Assert.AreEqual(DuplicateDetector.Jaccard(a, c), 0.33);
        Assert.AreEqual(DuplicateDetector.Jaccard(a, d), 0.00);
    }

    [TestMethod]
    public void CompareReturnsPerfectDuplicateWhenItemsAreIdentical()
    {
        var item1 = new Item
        (null, "Perro de cuatro patas",
            "Animal doméstico leal y peludo",
            "PetBrand",
            "X100",
            "",
            100,
            5,
            null,
            Catalog1, _user);
        var item2 = new Item
        (null, "Perro de cuatro patas",
            "Animal doméstico leal y peludo",
            "PetBrand",
            "X100",
            "",
            100,
            5,
            null,
            Catalog1, _user);

        var result = DuplicateDetector.Compare(item1, item2);

        Assert.AreEqual(1.0, result.JaccardTitle, 0.001);
        Assert.AreEqual(1.0, result.JaccardDescription, 0.001);
        Assert.AreEqual(1, result.BrandEq);
        Assert.AreEqual(1, result.ModelEq);
        Assert.AreEqual("DUPLICADO SUGERIDO", result.Level);

    }
    [TestMethod]
    public void CompareReturnsNoDuplicateWhenCompletelyDifferent()
    {
        var item1 = new Item
        (null, "Licuadora Philips",
            "Potente motor de 1000W",
            "Philips",
            "BlendPro",
            "",
            100,
            5,
            null,
            Catalog1, _user);
        var item2 = new Item
        (null, "Zapatillas Nike Air",
            "Comodidad y estilo deportivo",
            "Nike",
            "AirMax",
            "",
            100,
            5,
            null,
            Catalog1, _user);

        var result = DuplicateDetector.Compare(item1, item2);

        Assert.AreEqual(0.0, result.JaccardTitle, 0.001);
        Assert.AreEqual(0.0, result.JaccardDescription, 0.001);
        Assert.AreEqual(0, result.BrandEq);
        Assert.AreEqual(0, result.ModelEq);
        Assert.AreEqual("NO DUPLICADO", result.Level);
    }

    [TestMethod]
    public void CompareReturnsPossibleDuplicateWhenScoreWithinThreshold()
    {
        var item1 = new Item
        (null, "Notebook HP Pavilion 15",
            "Laptop con procesador Intel i7",
            "HP",
            "Pavilion",
            "",
            100,
            5,
            null,
            Catalog1, _user);
        var item2 = new Item
        (null, "HP Pavilion Laptop 15 pulgadas",
            "Procesador Intel y gran rendimiento",
            "HP",
            "Pavilion",
            "",
            100,
            5,
            null,
            Catalog1, _user);

        var result = DuplicateDetector.Compare(item1, item2);

        Assert.IsTrue(result.Score >= 0.60 && result.Score < 0.75);
        Assert.AreEqual("POSIBLE DUPLICADO", result.Level);
    }

    [TestMethod]
    public void Tokenize_RemovesStopwords()
    {
        var input = "Monitor De 24 pulgadas con resolución Full HD y puerto HDMI";
        List<string> lista = new List<string> { "monitor", "24", "pulgadas", "resolucion", "full", "hd", "puerto", "hdmi" };
        var expected = lista.Select(DuplicateDetector.Stem).ToList();
        var result = DuplicateDetector.Tokenize(input);
        CollectionAssert.AreEqual(expected, result);
    }
    
    [TestMethod]
    public void Tokenize_AppliesStemmingCorrectly()
    {
        var input = "corriendo televisores pantallas grandes";
        List<string> lista = new List<string> { "corr", "televisor", "pantall", "grand" };
        var result = DuplicateDetector.Tokenize(input);
        CollectionAssert.AreEqual(lista, result);
    }
    
    [TestMethod]
    public void Tokenize_EmptyTextReturnsEmptyList()
    {
        var result = DuplicateDetector.Tokenize("");
        Assert.AreEqual(0, result.Count);
    }
    [TestMethod]
    public void RemoveAccents_EmptyString_ReturnsEmpty()
    {
        var input = "";
        var result = DuplicateDetector.RemoveAccents(input);
        Assert.AreEqual("", result);
    }
    [TestMethod]
    public void AreEqual_IgnoresAccents()
    {
        Assert.IsTrue(DuplicateDetector.AreEqual("canción", "cancion"));
    }
    [TestMethod]
    public void AreEqual_IgnoresCase()
    {
        Assert.IsTrue(DuplicateDetector.AreEqual("PeRrO", "perro"));
    }
}
