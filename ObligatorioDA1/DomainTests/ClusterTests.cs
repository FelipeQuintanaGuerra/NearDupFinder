using Domain;

namespace DomainTests;

[TestClass] 
public class ClusterTests
{ 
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

}