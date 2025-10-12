using Domain;

namespace DomainTests;

[TestClass]
public class ClusterTests
{
    private Catalog _catalog;
    private Item _item1;
    private Item _item2;
    private Cluster _cluster;

    [TestInitialize]
    public void SetUp()
    {
        _catalog = new Catalog("Electrónica", "TVs y Audio");
        _item1 = new Item("TV", "Samsung", "Q90", "Smart TV 55\"", "Televisores", _catalog);
        _item2 = new Item("Samsung TV", "Samsung", "Q90", "Televisor 55 pulgadas", "Televisores", _catalog);
        _cluster = new Cluster(_catalog, _item1);
    }
    [TestMethod]
    public void Cluster_ShouldCreateCorrectly_WhenValidCatalogAndItem()
    { 
        var catalog = new Catalog("Catalog A", "Description");
        var item = new Item("TV", "Samsung", "Q90", "Smart TV", "Electronics", catalog);
        var cluster = new Cluster(catalog, item); 
        Assert.AreEqual(catalog, cluster.Catalog);
        Assert.AreEqual(item, cluster.CanonicalItem);
        Assert.IsTrue(cluster.Members.Contains(item)); 
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Cluster_ShouldThrowException_WhenItemIsNull()
    {
        var catalog = new Catalog("Catalog A", "Description");
        var cluster = new Cluster(catalog, null);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Cluster_ShouldThrowException_WhenItemBelongsToDifferentCatalog()
    {
        var catalogA = new Catalog("A", "Desc");
        var catalogB = new Catalog("B", "Desc");
        var item = new Item("TV", "Samsung", "Q90", "Smart TV", "Electronics", catalogB);
        var cluster = new Cluster(catalogA, item);
    }
    
    [TestMethod]
    public void AddItemCluster_ShouldAddNewItemToCluster_WhenValid()
    {
        _cluster.AddItemCluster(_item2);
        Assert.IsTrue(_cluster.Members.Contains(_item2));
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AddItemCluster_ShouldThrow_WhenItemIsNull()
    {
        _cluster.AddItemCluster(null);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AddItemCluster_ShouldThrow_WhenItemBelongsToDifferentCatalog()
    {
        var otherCatalog = new Catalog("Otro", "Catálogo distinto");
        var otherItem = new Item("TV", "Samsung", "Q90", "Smart TV", "Televisores", otherCatalog);

        _cluster.AddItemCluster(otherItem);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AddItemCluster_ShouldThrow_WhenItemAlreadyInCluster()
    {
        _cluster.AddItemCluster(_item1);
    }
    
    [TestMethod]
    public void RecalculateCanonical_ShouldSelectItemWithLongestDescription()
    {
        var longerDescItem = new Item("Samsung Q90", "Samsung", "Q90", new string('x', 300), "TV", _catalog);
        _cluster.AddItemCluster(longerDescItem);
        _cluster.RecalculateCanonical();
        Assert.AreEqual(longerDescItem, _cluster.CanonicalItem);
    }
    
    [TestMethod]
    public void RecalculateCanonical_ShouldSelectItemWithLongestTitle_WhenDescriptionsAreEqual()
    {
        var sameDesc1 = new Item("TV A", "Samsung", "Q90", "Desc", "TV", _catalog);
        var sameDesc2 = new Item("Televisor Samsung Q90 Ultra", "Samsung", "Q90", "Desc", "TV", _catalog);
        _cluster.AddItemCluster(sameDesc1);
        _cluster.AddItemCluster(sameDesc2);
        _cluster.RecalculateCanonical();
        Assert.AreEqual(sameDesc2, _cluster.CanonicalItem);
    }





}