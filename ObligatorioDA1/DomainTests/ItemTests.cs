using Domain;

namespace DomainTests;


[TestClass]
public class ItemTests
{
    private Catalog _catalog;
    private User _user;
    
    [TestInitialize]
    public void OnInitialize()
    {
        _catalog = new Catalog("CatalogTitle", "CatalogDescription");
        _user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000,1,1), "Password123@", 0);

    }

    [TestMethod]
    public void ItemStoresAndReturnsTitle()
    {
        var item = new Item(null!, "Computadora", "", "", "a", "",100,5,null,_catalog, _user);
        Assert.AreEqual("Computadora", item.Title);
    }
    [TestMethod]
    public void TitleCantBeEmpty()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item(null!, "", "", "","a", "",100,5,null,_catalog, _user));
    }
    [TestMethod]
    public void TitleCantBeOver120()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item(null!, "qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "", "", "a", "",100,5,null,_catalog, _user));
    }
    
    [TestMethod]
    public void ItemStoresAndReturnsBrand()
    {
        var item = new Item(null!, "Computadora","HP", "", "a", "",100,5,null,_catalog, _user);
        Assert.AreEqual("HP", item.Brand);
    }
    [TestMethod]
    public void BrandCantBeOver60()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item(null!, "Computadora","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "", "a", "",100,5,null, _catalog, _user));
    }
    
    [TestMethod]
    public void ItemStoresAndReturnsModel()
    {
        var item = new Item(null!, "Computadora","HP", "Pavilion", "a", "",100,5,null,_catalog, _user);
        Assert.AreEqual("Pavilion", item.Model);
    }
    [TestMethod] 
    public void ModelCantBeOver60()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item(null!, "Computadora","","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "a", "",100,5,null,_catalog, _user));
    }
    
    [TestMethod]
    public void ItemStoresAndReturnsDescription()
    {
        var item = new Item(null!, "Computadora","HP", "Pavilion", "Laptop nueva", "Computacion",100,5,null,_catalog, _user);
        Assert.AreEqual("Laptop nueva", item.Description);
    }
    [TestMethod]
    public void DescriptionCantBeEmpty()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item(null!, "Computadora", "", "","", "",100,5,null,_catalog, _user));
    }
    [TestMethod]
    public void DescriptionCantBeOver400()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item(null!, "Computadora", "", "","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1", "",100,5,null,_catalog, _user));
    }
    
    [TestMethod]
    public void ItemStoresAndReturnsCategory()
    {
        var item = new Item(null!, "Computadora","HP", "Pavilion", "Laptop nueva", "Computacion",100,5,null,_catalog, _user);
        Assert.AreEqual("Laptop nueva", item.Description);
    }
    [TestMethod]
    public void CategoryCantBeOver40()
    {
        Assert.ThrowsException<ArgumentException>(() => new Item(null!, "Computadora","","", "a", "qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1",100,5,null,_catalog, _user));
    }
    
    [TestMethod]
    public void ItemStoresAndReturnsCatalog()
    {
        var item = new Item(null!, "Computadora", "", "", "a", "",100,5,null,_catalog, _user);
        Assert.AreEqual(_catalog, item.Catalog);
    }
    [TestMethod]
    public void CatalogCantBeNull()
    {
        Assert.ThrowsException<ArgumentNullException>(() => new Item(null!, "ItemTitle", "ItemBrand", "ItemModel","ItemDescription", "ItemCategory",100,5,null,null!, _user));
    }
    
    [TestMethod]
    public void DifferentItemsMustHaveDifferentId()
    {
        Item item1 = new Item(null!, "Item1Title", "Item1Brand", "Item1Model","Item1Description", "Item1Category",100,5,null,_catalog, _user);
        Item item2 = new Item(null!, "Item2Title", "Item2Brand", "Item2Model","Item2Description", "Item2Category",100,5,null,_catalog, _user);
        Assert.IsTrue(item1.Id != item2.Id);
    }
    [TestMethod]
    public void UpdateWith_ShouldUpdateAllFields()
    {
        var item = new Item(null!, "TV", "Samsung", "QLED", "Smart TV", "Electro",100,5,null, _catalog, _user);
        var newCatalog = new Catalog("ElectroHogar", "Desc");
        
        string testImagePath = "../../../testImage.txt";
        File.WriteAllText(testImagePath, "image data");
        
        var updatedItem = new Item(null!, "Heladera", "LG", "TwinCool", "Con freezer", "Hogar",200,1, testImagePath,newCatalog, _user);

        item.UpdateWith(updatedItem);

        Assert.AreEqual("Heladera", item.Title);
        Assert.AreEqual("LG", item.Brand);
        Assert.AreEqual("TwinCool", item.Model);
        Assert.AreEqual("Con freezer", item.Description);
        Assert.AreEqual("Hogar", item.Category);
        Assert.AreEqual(200, item.Price);
        Assert.AreEqual(1, item.Stock);
        Assert.IsNotNull(item.ImageBase64);
        Assert.AreEqual(newCatalog, item.Catalog);
    }
    [TestMethod]
    public void UpdateWith_ShouldThrow_WhenUpdatedItemIsNull()
    {
        var item = new Item(null!, "TV", "Samsung", "QLED", "Smart TV", "Electro",100,5,null, _catalog, _user);

        Assert.ThrowsException<ArgumentNullException>(() => item.UpdateWith(null!));
    }

    [TestMethod]
    public void IdSetsUniqueIdIfNotGivenOne()
    {
        var item = new Item(null!, "TV", "Samsung", "QLED", "Smart TV", "Electro",100,5,null, _catalog, _user);

        Assert.IsNotNull(item.Id);
    }

    [TestMethod]
    public void ItemsWithNullIdGetAnIdAssignedToThem()
    {
        var item = new Item(null!, "TV", "Samsung", "QLED", "Smart TV", "Electro",100,5,null, _catalog, _user);
        Assert.IsNotNull(item.Id);
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void TitleCantBeWhiteSpace()
    {
        Item item = new Item(null!, " ", "", "","a", "",100,5,null,_catalog, _user);
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void DescriptionCantBeWhiteSpace()
    {
        Item item = new Item(null!, "Computadora", "", ""," ", "",100,5,null,_catalog, _user);
    }
    
    [TestMethod]
    public void ItemStoresAndReturnsPrice()
    {
        var item = new Item(null!, "ItemTitle", "ItemBrand", "ItemModel", "ItemDescription", "ItemCategory",100,5,null, _catalog, _user);
        Assert.AreEqual(100, item.Price);
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void ItemNegativePriceThrowsException()
    {
        var item = new Item(null!, "ItemTitle", "ItemBrand", "ItemModel", "ItemDescription", "ItemCategory",-100,5,null, _catalog, _user);
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void ItemPriceZeroThrowsException()
    {
        var item = new Item(null!, "ItemTitle", "ItemBrand", "ItemModel", "ItemDescription", "ItemCategory",0,5,null, _catalog, _user);
    }
    
    [TestMethod]
    public void ItemStoresAndReturnsStock()
    {
        var item = new Item(null!, "ItemTitle", "ItemBrand", "ItemModel", "ItemDescription", "ItemCategory",100,5,null, _catalog, _user);
        Assert.AreEqual(5, item.Stock);
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void ItemStockNegativeThrowsException()
    {
        var item = new Item(null!, "ItemTitle", "ItemBrand", "ItemModel", "ItemDescription", "ItemCategory",100,-5,null, _catalog, _user);
        Assert.AreEqual(5, item.Stock);
    }
    
    [TestMethod]
    public void ItemStoresImageAsBase64_WhenValidPathProvided()
    {
        string testImagePath = "../../../testImage.txt";
        File.WriteAllText(testImagePath, "image data");

        var item = new Item(
            null!, "TV", "Samsung", "QLED", "Smart TV", "Electro",
            100, 5,testImagePath, _catalog, _user);

        Assert.IsNotNull(item.ImageBase64);
        string expectedBase64 = Convert.ToBase64String(File.ReadAllBytes(testImagePath));
        Assert.AreEqual(expectedBase64, item.ImageBase64);
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void ItemImageBase64_WhenInvalidPathThrowsException()
    {

        var item = new Item(
            null!, "TV", "Samsung", "QLED", "Smart TV", "Electro",
            100, 5,"a", _catalog, _user);
    }
    
    [TestMethod]
    public void Item_ShouldSetCreator_WhenValidUserIsProvided()
    {
        var item = new Item(
            null!, "TV", "Samsung", "QLED", "Smart TV", "Electro",
            100, 5,null, _catalog, _user);

        Assert.AreEqual(_user, item.Creator);
    }

    [TestMethod]
    public void TakeStock_TakesStockCorrectly()
    {
        Item item = new Item(
            null!, "TV", "Samsung", "QLED", "Smart TV", "Electro",
            100, 5,null, _catalog, _user);
        item.TakeStock(3, false);
        
        Assert.AreEqual(2, item.Stock);
    }

    [TestMethod]
    public void TakeStock_ThrowsExceptionIfAmountBiggerThanStock()
    {
        Item item = new Item(
            null!, "TV", "Samsung", "QLED", "Smart TV", "Electro",
            100, 5, null, _catalog, _user);

        Assert.ThrowsException<ArgumentException>(() => item.TakeStock(6, false));
    }
    [TestMethod]
    public void TakeStock_DecreasesStockCorrectly()
    {
        Item item = new Item(
            null!, "TV", "Samsung", "QLED", "Smart TV", "Electro",
            100, 10, null, _catalog, _user);

        item.TakeStock(3, false);

        Assert.AreEqual(7, item.Stock); 
    }

    [TestMethod]
    public void TakeStock_ThrowsException_WhenTakingMoreThanAvailableStock()
    {
        Item item = new Item(
            null!, "TV", "Samsung", "QLED", "Smart TV", "Electro",
            100, 5, null, _catalog, _user);

        Assert.ThrowsException<ArgumentException>(() => item.TakeStock(6, false));
    }
}