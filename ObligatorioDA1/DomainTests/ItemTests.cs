using Domain;

namespace DomainTests;


[TestClass]
public class ItemTests
{
    //Tests titulo
    [TestMethod]
    public void ItemStoresAndReturnsTitle()
    {
        var item = new Item("Computadora", "", "");
        Assert.AreEqual("Computadora", item.Title);
    }
    [TestMethod]
    public void TitleCantBeEmpty()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item("", "", ""));
    }
    [TestMethod]
    public void TitleCantBeOver120()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item("qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "", ""));
    }
    
    //Tests marca
    [TestMethod]
    public void ItemStoresAndReturnsBrand()
    {
        var item = new Item("Computadora","HP", "");
        Assert.AreEqual("HP", item.Brand);
    }
    [TestMethod]
    public void BrandCantBeOver60()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item("Computadora","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", ""));
    }
    
    //Tests modelo
    [TestMethod]
    public void ItemStoresAndReturnsModel()
    {
        var item = new Item("Computadora","HP", "Pavilion");
        Assert.AreEqual("Pavilion", item.Model);
    }
    [TestMethod] 
    public void ModelCantBeOver60()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item("Computadora","","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1"));
    }
    
    //Tests descripcion
    [TestMethod]
    public void ItemStoresAndReturnsDescription()
    {
        var item = new Item("Computadora","HP", "Pavilion", "Laptop nueva");
        Assert.AreEqual("Laptop nueva", item.Description);
    }

}