using Domain;

namespace DomainTests;


[TestClass]
public class ItemTests
{
    //Tests nombre
    [TestMethod]
    public void ItemStoresAndReturnsName()
    {
        var item = new Item("Computadora");
        Assert.AreEqual("Computadora", item.Name);
    }
    [TestMethod]
    public void NameCantBeEmpty()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item(""));
    }

    
}