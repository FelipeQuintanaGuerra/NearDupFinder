using Domain;

namespace DomainTests
{
    [TestClass]
    public class ClusterTests
    {
        private Catalog _catalog;
        private Item _item1;
        private Item _item2;

        [TestInitialize]
        public void SetUp()
        {
            _catalog = new Catalog("Electrónica", "TVs y Audio");
            _item1 = new Item(1, "TV Samsung", "Samsung", "Q90", "Smart TV 55\"", "Televisores", _catalog);
            _item2 = new Item(2, "Televisor Samsung Q90", "Samsung", "Q90", "Televisor 55 pulgadas", "Televisores", _catalog);
        }

        [TestMethod]
        public void Cluster_ShouldCreateCorrectly_WithValidItems()
        {
            var items = new List<Item> { _item1, _item2 };
            var cluster = new Cluster(items);

            Assert.IsTrue(cluster.Members.Contains(_item1));
            Assert.IsTrue(cluster.Members.Contains(_item2));
            Assert.IsNotNull(cluster.CanonicalItem);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Cluster_ShouldThrow_WhenEmptyItemListProvided()
        {
            var cluster = new Cluster(new List<Item>());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Cluster_ShouldThrow_WhenItemsIsNull()
        {
            var cluster = new Cluster(null);
        }

        [TestMethod]
        public void Cluster_ShouldSelectCanonicalItem_ByLongestDescriptionThenTitle()
        {
            var itemA = new Item(1, "TV A", "Samsung", "Q90", "Desc corta", "TV", _catalog);
            var itemB = new Item(2, "Televisor Samsung Q90 Ultra", "Samsung", "Q90", "Descripción mucho más larga", "TV", _catalog);

            var cluster = new Cluster(new[] { itemA, itemB });

            Assert.AreEqual(itemB, cluster.CanonicalItem);
        }

        [TestMethod]
        public void Cluster_ShouldSelectCanonicalItem_ByTitleLength_WhenDescriptionsEqual()
        {
            var itemA = new Item(1, "TV", "Samsung", "Q90", "Desc igual", "TV", _catalog);
            var itemB = new Item(2, "Televisor Samsung Q90 Ultra", "Samsung", "Q90", "Desc igual", "TV", _catalog);

            var cluster = new Cluster(new[] { itemA, itemB });

            Assert.AreEqual(itemB, cluster.CanonicalItem);
        }

        [TestMethod]
        public void Cluster_ShouldExposeAllMembers_AsReadOnlyCollection()
        {
            var cluster = new Cluster(new[] { _item1, _item2 });
            Assert.AreEqual(2, cluster.Members.Count);
        }

        [TestMethod]
        public void Cluster_ShouldPickFirstItem_WhenAllCriteriaAreEqual()
        {
            var itemA = new Item(1, "TV", "Samsung", "Q90", "Desc", "TV", _catalog);
            var itemB = new Item(2, "TV", "Samsung", "Q90", "Desc", "TV", _catalog);

            var cluster = new Cluster(new[] { itemA, itemB });

            Assert.AreEqual(itemA, cluster.CanonicalItem);
        }
    }
}
