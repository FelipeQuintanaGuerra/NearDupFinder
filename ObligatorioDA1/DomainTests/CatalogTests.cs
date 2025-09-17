using Domain;

namespace DomainTests;

[TestClass]
public class CatalogTests
{
    //Tests titulo
    [TestMethod]
    public void CatalogStoresAndReturnsTitle()
    {
        var catalog = new Catalog("Catalogo");
        Assert.AreEqual("Catalogo", catalog.Title);
    }
    [TestMethod]
    public void TitleCantBeEmpty()
    {
        Assert.ThrowsException<ArgumentException>(() => new Catalog(""));
    }
    
}