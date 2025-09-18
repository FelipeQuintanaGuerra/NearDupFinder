using Domain;

namespace DomainTests;


[TestClass]
public class ItemTests
{
    //Tests titulo
    [TestMethod]
    public void ItemStoresAndReturnsTitle()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        var item = new Item("Computadora", "", "", "a", "",catalog);
        Assert.AreEqual("Computadora", item.Title);
    }
    [TestMethod]
    public void TitleCantBeEmpty()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        Assert.ThrowsException<NullReferenceException>(() => new Item("", "", "","a", "",catalog));
    }
    [TestMethod]
    public void TitleCantBeOver120()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        Assert.ThrowsException<ArgumentException>(() => new Item("qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "", "", "a", "",catalog));
    }
    
    //Tests marca
    [TestMethod]
    public void ItemStoresAndReturnsBrand()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        var item = new Item("Computadora","HP", "", "a", "",catalog);
        Assert.AreEqual("HP", item.Brand);
    }
    [TestMethod]
    public void BrandCantBeOver60()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        Assert.ThrowsException<ArgumentException>(() => new Item("Computadora","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "", "a", "",catalog));
    }
    
    //Tests modelo
    [TestMethod]
    public void ItemStoresAndReturnsModel()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        var item = new Item("Computadora","HP", "Pavilion", "a", "",catalog);
        Assert.AreEqual("Pavilion", item.Model);
    }
    [TestMethod] 
    public void ModelCantBeOver60()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        Assert.ThrowsException<ArgumentException>(() => new Item("Computadora","","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "a", "",catalog));
    }
    
    //Tests descripcion
    [TestMethod]
    public void ItemStoresAndReturnsDescription()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        var item = new Item("Computadora","HP", "Pavilion", "Laptop nueva", "Computacion",catalog);
        Assert.AreEqual("Laptop nueva", item.Description);
    }
    [TestMethod]
    public void DescriptionCantBeEmpty()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        Assert.ThrowsException<NullReferenceException>(() => new Item("Computadora", "", "","", "",catalog));
    }
    [TestMethod]
    public void DescriptionCantBeOver400()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        Assert.ThrowsException<ArgumentException>(() => new Item("Computadora", "", "","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "",catalog));
    }
    
    //Tests categoria
    [TestMethod]
    public void ItemStoresAndReturnsCategory()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        var item = new Item("Computadora","HP", "Pavilion", "Laptop nueva", "Computacion",catalog);
        Assert.AreEqual("Laptop nueva", item.Description);
    }
    [TestMethod]
    public void CategoryCantBeOver40()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        Assert.ThrowsException<ArgumentException>(() => new Item("Computadora","","", "a", "qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1",catalog));
    }
    
    [TestMethod]
    public void ItemStoresAndReturnsCatalog()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        var item = new Item("Computadora", "", "", "a", "", catalog);
        Assert.AreEqual(catalog, item.Catalog);
    }
    [TestMethod]
    public void CatalogCantBeNull()
    {
        Assert.ThrowsException<ArgumentNullException>(() => new Item("ItemTitle", "ItemBrand", "ItemModel","ItemDescription", "ItemCategory",null));
    }

    [TestMethod]
    public void ItemIdMustBeGreaterThan0()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        Item item = new Item("ItemTitle", "ItemBrand", "ItemModel","ItemDescription", "ItemCategory",catalog);
        Assert.IsTrue(item.Id>0);
    }
    
    [TestMethod]
    public void DifferentItemsMustHaveDifferentId()
    {
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        Item item1 = new Item("Item1Title", "Item1Brand", "Item1Model","Item1Description", "Item1Category",catalog);
        Item item2 = new Item("Item2Title", "Item2Brand", "Item2Model","Item2Description", "Item2Category",catalog);
        Assert.IsTrue(item1.Id != item2.Id);
    }
}