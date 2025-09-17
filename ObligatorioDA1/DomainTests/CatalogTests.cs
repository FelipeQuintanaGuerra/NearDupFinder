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
    [TestMethod]
    public void TitleCantBeOver120()
    {
        Assert.ThrowsException<ArgumentException>(() => new Catalog("qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1"));
    }
    
    //Tests descripcion
    [TestMethod]
    public void CatalogStoresAndReturnsDescription()
    {
        var catalog = new Catalog("Catalogo","Catalogo de electrodomesticos");
        Assert.AreEqual("Catalogo de electrodomesticos", catalog.Description);
    }
    
}