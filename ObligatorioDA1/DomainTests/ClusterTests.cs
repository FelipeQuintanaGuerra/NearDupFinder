using Domain;

namespace DomainTests
{
    [TestClass]
    public class ClusterTests
    {
        private Catalog _catalog;
        private Item _item1;
        private Item _item2;
        private User _user;

        [TestInitialize]
        public void OnInitialize()
        {
            _user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000, 1, 1), "Password123@", 0);
            _catalog = new Catalog("Electrónica", "TVs y Audio");
            _item1 = new Item("1", "TV Samsung", "Samsung", "Q90", "Smart TV 55\"", "Televisores", 100, 5, null,
                _catalog, _user);
            _item2 = new Item("2", "Televisor Samsung Q90", "Samsung", "Q90", "Televisor 55 pulgadas", "Televisores",
                100, 6, null, _catalog, _user);
        }

        [TestMethod]
        public void Cluster_ShouldCreateCorrectly_WithValidItems()
        {
            var items = new List<Item> { _item1, _item2 };
            var cluster = new Cluster(items);

            Assert.IsTrue(cluster.Members.Contains(_item1), "El ítem 1 no está en el clúster.");
            Assert.IsTrue(cluster.Members.Contains(_item2), "El ítem 2 no está en el clúster.");
            Assert.IsNotNull(cluster.CanonicalItem, "El ítem canónico no debería ser nulo.");
        }

        [TestMethod]
        public void Cluster_ShouldThrow_WhenEmptyItemListProvided()
        {
            var ex = Assert.ThrowsException<ArgumentException>(() => new Cluster(new List<Item>()));
            Assert.AreEqual("La lista de ítems no puede ser nula ni vacía.", ex.Message);
        }

        [TestMethod]
        public void Cluster_ShouldThrow_WhenItemsIsNull()
        {
            var ex = Assert.ThrowsException<ArgumentException>(() => new Cluster(null!));
            Assert.AreEqual("La lista de ítems no puede ser nula ni vacía.", ex.Message);
        }

        [TestMethod]
        public void Cluster_ShouldSelectCanonicalItem_ByLongestDescriptionThenTitle()
        {
            var itemA = new Item("1", "TV A", "Samsung", "Q90", "Desc corta", "TV", 100, 5, null, _catalog, _user);
            var itemB = new Item("2", "Televisor Samsung Q90 Ultra", "Samsung", "Q90", "Descripción mucho más larga",
                "TV", 100, 5, null, _catalog, _user);

            var cluster = new Cluster(new List<Item> { itemA, itemB });

            Assert.AreEqual(itemB, cluster.CanonicalItem, "El ítem con descripción más larga debería ser el canónico.");
        }

        [TestMethod]
        public void Cluster_ShouldSelectCanonicalItem_ByTitleLength_WhenDescriptionsEqual()
        {
            var itemA = new Item("1", "TV", "Samsung", "Q90", "Desc igual", "TV", 100, 5, null, _catalog, _user);
            var itemB = new Item("2", "Televisor Samsung Q90 Ultra", "Samsung", "Q90", "Desc igual", "TV", 100, 5, null,
                _catalog, _user);

            var cluster = new Cluster(new List<Item> { itemA, itemB });

            Assert.AreEqual(itemB, cluster.CanonicalItem, "El ítem con título más largo debería ser el canónico.");
        }

        [TestMethod]
        public void Cluster_ShouldExposeAllMembers_AsReadOnlyCollection()
        {
            var cluster = new Cluster(new List<Item> { _item1, _item2 });
            Assert.AreEqual(2, cluster.Members.Count, "El clúster debería tener exactamente 2 ítems.");
        }

        [TestMethod]
        public void Cluster_ShouldPickFirstItem_WhenAllCriteriaAreEqual()
        {
            var itemA = new Item("1", "TV", "Samsung", "Q90", "Desc", "TV", 100, 5, null, _catalog, _user);
            var itemB = new Item("2", "TV", "Samsung", "Q90", "Desc", "TV", 100, 5, null, _catalog, _user);

            var cluster = new Cluster(new List<Item> { itemA, itemB });

            Assert.AreEqual(itemA, cluster.CanonicalItem,
                "Si todos los criterios son iguales, el primer ítem debería ser el canónico.");
        }

        [TestMethod]
        public void ConfigureCanonical_setea_imagen_precio_y_umbral()
        {
            var catalog = new Catalog("Test", "Descripcion de test");

            var i1 = new Item("A", "A", "brand", "model", "desc", "cat", 100, 3, "imgA", catalog, _user);
            var i2 = new Item("B", "B", "brand", "model", "desc", "cat", 200, 5, "imgB", catalog, _user);
            var cluster = new Cluster(new List<Item> { i1, i2 });

            cluster.ConfigureCanonical("imgB", 199.90m, 2, _user);

            Assert.AreEqual("imgB", cluster.CanonicalImageBase64);
            Assert.AreEqual(199.90m, cluster.CanonicalPrice);
            Assert.AreEqual(2, cluster.MinStockThreshold);
        }

        [TestMethod]
        public void ConfigureCanonical_permite_sin_imagen()
        {
            var catalog = new Catalog("Test", "Descripcion de test");

            var i1 = new Item("A", "A", "brand", "model", "desc", "cat", 100, 3, "imgA", catalog, _user);
            var cluster = new Cluster(new List<Item> { i1 });

            cluster.ConfigureCanonical(null, 10m, 0, _user);

            Assert.IsNull(cluster.CanonicalImageBase64);
            Assert.AreEqual(10m, cluster.CanonicalPrice);
            Assert.AreEqual(0, cluster.MinStockThreshold);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ConfigureCanonical_lanza_si_precio_no_es_positivo()
        {
            var catalog = new Catalog("Test", "Descripcion de test");
            var i1 = new Item("A", "A", "brand", "model", "desc", "cat", 100, 3, null, catalog, _user);
            var cluster = new Cluster(new List<Item> { i1 });

            cluster.ConfigureCanonical("imgA", 0m, 0, _user);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ConfigureCanonical_lanza_si_umbral_es_negativo()
        {
            var catalog = new Catalog("Test", "Descripcion de test");
            var i1 = new Item("A", "A", "brand", "model", "desc", "cat", 100, 3, null, catalog, _user);
            var cluster = new Cluster(new List<Item> { i1 });

            cluster.ConfigureCanonical("imgA", 10m, -1, _user);
        }

        [TestMethod]
        public void RestarStock_Deberia_RestarStock_correctamente_ordenado_por_stock()
        {
            Catalog catalog = new Catalog("Electrónica", "TVs y Audio");
            Item itemA = new Item("A", "Prod A", "Brand", "M1", "Desc", "Cat", 100, 5, null, catalog, _user);
            Item itemB = new Item("B", "Prod B", "Brand", "M2", "Desc", "Cat", 100, 2, null, catalog, _user);
            Item itemC = new Item("B", "Prod B", "Brand", "M2", "Desc", "Cat", 100, 10, null, catalog, _user);
            catalog.AddItem(itemA);
            catalog.AddItem(itemB);
            Cluster cluster = new Cluster(new List<Item>() { itemA, itemB, itemC });
            catalog.AddCluster(cluster);

            cluster.TakeStock(6);

            Assert.AreEqual(0, cluster.Members[1].Stock);
            Assert.AreEqual(1, cluster.Members[0].Stock);
            Assert.AreEqual(10, cluster.Members[2].Stock);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TakeStock_ShouldThrowException_WhenTakingMoreThanAvailableStock()
        {
            var itemA = new Item("1", "TV A", "Samsung", "Q90", "Smart TV", "Televisores", 100, 3, null, _catalog,
                _user);
            var itemB = new Item("2", "TV B", "Samsung", "Q90", "Smart TV", "Televisores", 100, 2, null, _catalog,
                _user);

            var cluster = new Cluster(new List<Item> { itemA, itemB });

            cluster.TakeStock(6);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TakeStock_ShouldThrowException_WhenTakingZeroOrNegativeAmount()
        {
            var itemA = new Item("1", "TV A", "Samsung", "Q90", "Smart TV", "Televisores", 100, 3, null, _catalog, _user);
            var itemB = new Item("2", "TV B", "Samsung", "Q90", "Smart TV", "Televisores", 100, 2, null, _catalog, _user);

            var cluster = new Cluster(new List<Item> { itemA, itemB });

            cluster.TakeStock(0);
            cluster.TakeStock(-1);
        }
    }
}
