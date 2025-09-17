using Domain;

namespace DomainTests;


[TestClass]
public class ItemTests
{
    //Tests nombre
    [TestMethod]
    public void ItemStoresAndReturnsTitle()
    {
        var item = new Item("Computadora");
        Assert.AreEqual("Computadora", item.Title);
    }
    [TestMethod]
    public void TitleCantBeEmpty()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item(""));
    }
    [TestMethod]
    public void TitleCantBeOver120()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item("qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1"));
    }
    
}