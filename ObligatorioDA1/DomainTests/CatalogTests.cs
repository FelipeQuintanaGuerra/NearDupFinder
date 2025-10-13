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
    public void DescriptionCantBeOver400()
    {
        Assert.ThrowsException<ArgumentException>(() => new Catalog("Catalogo","qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|qqqqqqqqqqqqqqqqqqq|1"));
    }
    [TestMethod]
    public void AddItem_ShouldStoreItemInCatalog()
    {
        var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
        var item = new Item("","Televisor", "Samsung", "QLED", "Smart TV", "Electro", catalog);

        catalog.AddItem(item);

        Assert.AreEqual(1, catalog.Items.Count); 
        Assert.AreEqual("Televisor", catalog.Items.First().Title);
    }

    [TestMethod]
    public void RemoveItem_ShouldDeleteItemFromCatalog()
    {
        var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
        var item = new Item("","Televisor","Samsung", "QLED", "Smart TV", "Electro", catalog);

        catalog.AddItem(item);
        catalog.RemoveItem(item);

        Assert.AreEqual(0, catalog.Items.Count);
    }
    
    [TestMethod]
    public void RemoveItem_NotInCatalog_ShouldThrow()
    {
        var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
        var otroCatalogo = new Catalog("Electro Hogar", "Otro catálogo distinto");
        var foreignItem = new Item("","Plancha", "Philips", "3000", "Plancha a vapor", "Electro", otroCatalogo);

        Assert.ThrowsException<ArgumentException>(() => catalog.RemoveItem(foreignItem));
    }

    
    [TestMethod]
    public void AddItem_NullParams_ShouldThrow()
    {
        var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
        Assert.ThrowsException<ArgumentNullException>(() => catalog.RemoveItem(null!));
    }
    
    
    [TestMethod]
    public void RemoveItem_Null_ShouldThrow()
    {
        var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
        Assert.ThrowsException<ArgumentNullException>(() => catalog.RemoveItem(null!));
    }
  
    [TestMethod]
    public void Update_ShouldChangeTitleAndDescriptionCorrectly()
    {
        var catalog = new Catalog("OldTitle", "OldDescription");
        var item = new Item("","Laptop", "Dell", "XPS13", "Ultrabook", "Computadoras", catalog);
        catalog.AddItem(item);

        catalog.Update("NewTitle", "NewDescription");

        Assert.AreEqual("NewTitle", catalog.Title);
        Assert.AreEqual("NewDescription", catalog.Description);
        Assert.AreEqual(1, catalog.Items.Count);
        Assert.AreEqual(item, catalog.Items.First());
    }
    
    [ExpectedException(typeof(NullReferenceException))]
    public void Update_ShouldThrow_WhenNewTitleIsEmpty()
    {
        var catalog = new Catalog("Title", "Desc");
        catalog.Update("", "Nueva desc");
    }

    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Update_ShouldThrow_WhenNewDescriptionTooLong()
    {
        var catalog = new Catalog("Title", "Desc");
        string longDesc = new string('A', 401);

        catalog.Update("Nuevo", longDesc);
    }
    
    
    public void AddDuplicateStoresDuplicateInCatalog()
    {
        var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
        var item1 = new Item("","Televisor", "Samsung", "QLED", "Smart TV", "Electro", catalog);
        var item2 = new Item("","Televisor", "Samsung", "QLED", "Smart TV", "Electro", catalog);
        var duplicate = new Duplicate(item1, item2);

        catalog.AddDuplicate(duplicate);

        Assert.AreEqual(1, catalog.Duplicates.Count);
        
    }
    
    [TestMethod]
    public void AddDuplicateAlreadyInCatalogThrowsArgumentException()
    {
        var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
        var item1 = new Item("","Televisor", "Samsung", "QLED", "Smart TV", "Electro", catalog);
        var item2 = new Item("","Televisor", "Samsung", "QLED", "Smart TV", "Electro", catalog);
        var duplicate = new Duplicate(item1, item2);

        catalog.AddDuplicate(duplicate);
        Assert.ThrowsException<ArgumentException>(() => catalog.AddDuplicate(duplicate));
    }
    
    [TestMethod]
    public void AddNullDuplicateThrowsArgumentNullException()
    {
        var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");

        Assert.ThrowsException<ArgumentNullException>(() => catalog.AddDuplicate(null!));
    }
    
    [TestMethod]
    public void RemoveDuplicateDeletesDuplicateFromCatalog()
    {
        var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
        var item1 = new Item("","Televisor", "Samsung", "QLED", "Smart TV", "Electro", catalog);
        var item2 = new Item("","Televisor", "Samsung", "QLED", "Smart TV", "Electro", catalog);
        var duplicate = new Duplicate(item1, item2);

        catalog.AddDuplicate(duplicate);
        Assert.AreEqual(1, catalog.Duplicates.Count);
        catalog.RemoveDuplicate(duplicate);
        Assert.AreEqual(0, catalog.Duplicates.Count);
    }
    [TestMethod]
    public void RemoveDuplicateNotInCatalogThrowsArgumentException()
    {
        var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
        var item1 = new Item("","Televisor", "Samsung", "QLED", "Smart TV", "Electro", catalog);
        var item2 = new Item("","Televisor", "Samsung", "QLED", "Smart TV", "Electro", catalog);
        var duplicate = new Duplicate(item1, item2);

        Assert.ThrowsException<ArgumentException>(() => catalog.RemoveDuplicate(duplicate));
    }

    [TestMethod]
    public void RemoveNullDuplicateThrowsArgumentNullException()
    {
        var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");

        Assert.ThrowsException<ArgumentNullException>(() => catalog.RemoveDuplicate(null!));
    }
    [TestMethod]
    public void AddCluster_ShouldAddClusterCorrectly()
    {
        var catalog = new Catalog("Catálogo A", "Descripción");
        var item = new Item("","Item 1", "Marca", "Modelo", "Desc", "Cat", catalog);
        var cluster = new Cluster(catalog, item);
        catalog.AddCluster(cluster);
        Assert.IsTrue(catalog.Clusters.Contains(cluster));
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AddCluster_ShouldThrowException_WhenClusterIsNull()
    {
        var catalog = new Catalog("Catálogo A", "Descripción");
        catalog.AddCluster(null);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AddCluster_ShouldThrowException_WhenClusterBelongsToDifferentCatalog()
    {
        var catalogA = new Catalog("A", "Desc");
        var catalogB = new Catalog("B", "Desc");
        var item = new Item("","Item", "Brand", "Model", "Desc", "Cat", catalogB);
        var cluster = new Cluster(catalogB, item);
        catalogA.AddCluster(cluster);
    }

}
