using Domain;

namespace DomainTests
{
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
            _item1 = new Item("","TV", "Samsung", "Q90", "Smart TV 55\"", "Televisores", _catalog);
            _item2 = new Item("","Samsung TV", "Samsung", "Q90", "Televisor 55 pulgadas", "Televisores", _catalog);
            _cluster = new Cluster(_catalog, _item1);
        }

        [TestMethod]
        public void Cluster_ShouldCreateCorrectly_WhenValidCatalogAndItem()
        {
            var catalog = new Catalog("Catalog A", "Description");
            var item = new Item("","TV", "Samsung", "Q90", "Smart TV", "Electronics", catalog);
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
            var item = new Item("","TV", "Samsung", "Q90", "Smart TV", "Electronics", catalogB);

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
            var otherItem = new Item("","TV", "Samsung", "Q90", "Smart TV", "Televisores", otherCatalog);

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
            var longerDescItem = new Item("","Samsung Q90", "Samsung", "Q90", new string('x', 300), "TV", _catalog);

            _cluster.AddItemCluster(longerDescItem);
            _cluster.RecalculateCanonical();

            Assert.AreSame(longerDescItem, _cluster.CanonicalItem);
        }

        [TestMethod]
        public void RecalculateCanonical_ShouldSelectItemWithLongestTitle_WhenDescriptionsAreEqual()
        {
            var catalog = new Catalog("Electrónica", "TVs y Audio");
            var item1 = new Item("","TV A", "Samsung", "Q90", "Desc", "TV", catalog);
            var item2 = new Item("","Televisor Samsung Q90 Ultra", "Samsung", "Q90", "Desc", "TV", catalog);
            var cluster = new Cluster(catalog, item1);

            cluster.AddItemCluster(item2);
            cluster.RecalculateCanonical();

            Assert.AreEqual(item2.Title, cluster.CanonicalItem.Title);
        }

        [TestMethod]
        public void MergeCluster_ShouldCombineMembersAndRecalculateCanonical()
        {
            var catalog = new Catalog("Electrónica", "TVs y Audio");
            var item1 = new Item("","TV A", "Samsung", "Q90", "Desc", "TV", catalog);
            var item2 = new Item("","Televisor Samsung Q90 Ultra", "Samsung", "Q90", "Desc", "TV", catalog);
            var item3 = new Item("","Samsung TV Plus", "Samsung", "Q90", "Descripción extra larga", "TV", catalog);

            var clusterA = new Cluster(catalog, item1);
            var clusterB = new Cluster(catalog, item2);
            clusterB.AddItemCluster(item3);

            clusterA.MergeCluster(clusterB);

            Assert.AreEqual(3, clusterA.Members.Count, "El cluster fusionado debe contener todos los miembros.");
            Assert.AreEqual(item3.Title, clusterA.CanonicalItem.Title);
        }
        [TestMethod]    
        public void RemoveItemCluster_ShouldRemoveItemAndRecalculateCanonical_WhenItemIsCanonical()
        {
            var catalog = new Catalog("Electrónica", "TVs y Audio");
            var item1 = new Item("","TV A", "Samsung", "Q90", "Descripción corta", "TV", catalog);
            var item2 = new Item("","Televisor Samsung Q90 Ultra", "Samsung", "Q90", "Descripción más larga", "TV", catalog);
            var item3 = new Item("","Samsung TV Plus", "Samsung", "Q90", "Descripción media", "TV", catalog);

            var cluster = new Cluster(catalog, item1);
            cluster.AddItemCluster(item2);
            cluster.AddItemCluster(item3);

            var canonicalBefore = cluster.CanonicalItem;
            Assert.AreEqual(item2, canonicalBefore, "El canónico inicial debería ser item2 por su descripción más larga.");

            cluster.RemoveItemCluster(item2);

            Assert.IsFalse(cluster.Members.Contains(item2), "El ítem eliminado no debería seguir en el clúster.");
            Assert.AreNotEqual(canonicalBefore, cluster.CanonicalItem, "El canónico debería recalcularse después de eliminar el anterior.");
        }
        
        [TestMethod]
        public void IsItemInCluster_ShouldReturnTrue_WhenItemBelongsToCluster()
        {
            var catalog = new Catalog("Electrónica", "TVs y Audio");
            var item1 = new Item("","TV A", "Samsung", "Q90", "Desc", "TV", catalog);
            var item2 = new Item("","Televisor Samsung Q90 Ultra", "Samsung", "Q90", "Desc", "TV", catalog);
            var cluster = new Cluster(catalog, item1);
            cluster.AddItemCluster(item2);

            var result = cluster.IsItemInCluster(item2);

            Assert.IsTrue(result);
        }
        
        [TestMethod]
        public void IsItemInCluster_ShouldReturnFalse_WhenItemDoesNotBelongToCluster()
        {
            var catalog = new Catalog("Electrónica", "TVs y Audio");
            var item1 = new Item("","TV A", "Samsung", "Q90", "Desc", "TV", catalog);
            var item2 = new Item("","Televisor Samsung Q90 Ultra", "Samsung", "Q90", "Desc", "TV", catalog);
            var cluster = new Cluster(catalog, item1);

            var result = cluster.IsItemInCluster(item2);

            Assert.IsFalse(result);
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void IsItemInCluster_ShouldThrow_WhenItemIsNull()
        {
            var catalog = new Catalog("Electrónica", "TVs y Audio");
            var item1 = new Item("","TV A", "Samsung", "Q90", "Desc", "TV", catalog);
            var cluster = new Cluster(catalog, item1);

            cluster.IsItemInCluster(null);
        }


    }
}
