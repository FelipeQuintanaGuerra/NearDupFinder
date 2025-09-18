using Domain;

namespace DomainTests;

[TestClass]
public class CatalogTests
{
    //Tests titulo
    [TestMethod]
    public void CatalogStoresAndReturnsTitle()
    {
        var catalog = new Catalog("Catalogo", "a");
        Assert.AreEqual("Catalogo", catalog.Title);
    }
    [TestMethod]
    public void TitleCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() => new Catalog("", "a"));
    }
    [TestMethod]
    public void TitleCantBeOver120()
    {
        Assert.ThrowsException<ArgumentException>(() => new Catalog("qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "a"));
    }
    
    //Tests descripcion
    [TestMethod]
    public void CatalogStoresAndReturnsDescription()
    {
        var catalog = new Catalog("Catalogo","Catalogo de electrodomesticos");
        Assert.AreEqual("Catalogo de electrodomesticos", catalog.Description);
    }
    [TestMethod]
    public void DescriptionCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() => new Catalog("Catalogo", ""));
    }
    [TestMethod]
    public void DescriptionCantBeOver400()
    {
        Assert.ThrowsException<ArgumentException>(() => new Catalog("Catalogo","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1"));
    }
}