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

    
}