using Domain;

namespace DomainTests;


[TestClass]
public class ItemTests
{
    //Tests titulo
    [TestMethod]
    public void ItemStoresAndReturnsTitle()
    {
        var item = new Item("Computadora", "", "", "a", "");
        Assert.AreEqual("Computadora", item.Title);
    }
    [TestMethod]
    public void TitleCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() => new Item("", "", "","a", ""));
    }
    [TestMethod]
    public void TitleCantBeOver120()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item("qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "", "", "a", ""));
    }
    
    //Tests marca
    [TestMethod]
    public void ItemStoresAndReturnsBrand()
    {
        var item = new Item("Computadora","HP", "", "a", "");
        Assert.AreEqual("HP", item.Brand);
    }
    [TestMethod]
    public void BrandCantBeOver60()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item("Computadora","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "", "a", ""));
    }
    
    //Tests modelo
    [TestMethod]
    public void ItemStoresAndReturnsModel()
    {
        var item = new Item("Computadora","HP", "Pavilion", "a", "");
        Assert.AreEqual("Pavilion", item.Model);
    }
    [TestMethod] 
    public void ModelCantBeOver60()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item("Computadora","","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "a", ""));
    }
    
    //Tests descripcion
    [TestMethod]
    public void ItemStoresAndReturnsDescription()
    {
        var item = new Item("Computadora","HP", "Pavilion", "Laptop nueva", "Computacion");
        Assert.AreEqual("Laptop nueva", item.Description);
    }
    [TestMethod]
    public void DescriptionCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() => new Item("Computadora", "", "","", ""));
    }
    [TestMethod]
    public void DescriptionCantBeOver400()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item("Computadora", "", "","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", ""));
    }
    
    //Tests categoria
    [TestMethod]
    public void ItemStoresAndReturnsCategory()
    {
        var item = new Item("Computadora","HP", "Pavilion", "Laptop nueva", "Computacion");
        Assert.AreEqual("Laptop nueva", item.Description);
    }
    [TestMethod]
    public void CategoryCantBeOver60()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item("Computadora","","", "a", "qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1"));
    }
    
    //Tests titulo
    [TestMethod]
    public void ItemStoresAndReturnsCatalog()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        var item = new Item("Computadora", "", "", "a", "", catalog);
        Assert.AreEqual(catalog, item.Catalog);
    }
}