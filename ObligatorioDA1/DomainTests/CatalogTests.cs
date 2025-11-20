using Domain;

namespace DomainTests
{
    [TestClass]
    public class CatalogTests
    {
        private User _user;
        [TestInitialize]
        public void OnInitialize()
        {
            _user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000,1,1), "Password123@", 0);
        }

        [TestMethod]
        public void CatalogStoresAndReturnsTitle()
        {
            var catalog = new Catalog("Catalogo", "a");
            Assert.AreEqual("Catalogo", catalog.Title);
        }

        [TestMethod]
        public void TitleCantBeEmpty()
        {
            Assert.ThrowsException<ArgumentException>(() => new Catalog("", "a"));
        }

        [TestMethod]
        public void TitleCantBeOver120()
        {
            Assert.ThrowsException<ArgumentException>(() => new Catalog(new string('q', 121), "a"));
        }

        [TestMethod]
        public void CatalogStoresAndReturnsDescription()
        {
            var catalog = new Catalog("Catalogo", "Catalogo de electrodomesticos");
            Assert.AreEqual("Catalogo de electrodomesticos", catalog.Description);
        }

        [TestMethod]
        public void DescriptionCantBeOver400()
        {
            Assert.ThrowsException<ArgumentException>(() => new Catalog("Catalogo", new string('q', 401)));
        }

        [TestMethod]
        public void AddItem_ShouldStoreItemInCatalog()
        {
            var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
            var item = new Item("1", "Televisor", "Samsung", "QLED", "Smart TV", "Electro",100,5, null,catalog, _user);

            catalog.AddItem(item);

            Assert.AreEqual(1, catalog.Items.Count);
            Assert.AreEqual("Televisor", catalog.Items.First().Title);
        }

        [TestMethod]
        public void RemoveItem_ShouldDeleteItemFromCatalog()
        {
            var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
            var item = new Item("1", "Televisor", "Samsung", "QLED", "Smart TV", "Electro",100,5,null, catalog, _user);

            catalog.AddItem(item);
            catalog.RemoveItem(item);

            Assert.AreEqual(0, catalog.Items.Count);
        }

        [TestMethod]
        public void RemoveItem_NotInCatalog_ShouldThrow()
        {
            var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
            var otroCatalogo = new Catalog("Electro Hogar", "Otro catálogo distinto");
            var foreignItem = new Item("1", "Plancha", "Philips", "3000", "Plancha a vapor", "Electro",100,5, null,otroCatalogo, _user);

            Assert.ThrowsException<ArgumentException>(() => catalog.RemoveItem(foreignItem));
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
            var item = new Item("1", "Laptop", "Dell", "XPS13", "Ultrabook", "Computadoras",100,5, null,catalog, _user);
            catalog.AddItem(item);

            catalog.Update("NewTitle", "NewDescription");

            Assert.AreEqual("NewTitle", catalog.Title);
            Assert.AreEqual("NewDescription", catalog.Description);
            Assert.AreEqual(1, catalog.Items.Count);
            Assert.AreEqual(item, catalog.Items.First());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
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

        [TestMethod]
        public void AddDuplicateStoresDuplicateInCatalog()
        {
            var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
            var item1 = new Item("1", "Televisor", "Samsung", "QLED", "Smart TV", "Electro",100,5, null,catalog, _user);
            var item2 = new Item("2", "Televisor", "Samsung", "QLED", "Smart TV", "Electro",100,5, null,catalog, _user);
            var duplicate = new Duplicate(item1, item2);

            catalog.AddDuplicate(duplicate);

            Assert.AreEqual(1, catalog.Duplicates.Count);
        }

        [TestMethod]
        public void AddDuplicateAlreadyInCatalogThrowsArgumentException()
        {
            var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");
            var item1 = new Item("1", "Televisor", "Samsung", "QLED", "Smart TV", "Electro",100,5, null,catalog, _user);
            var item2 = new Item("2", "Televisor", "Samsung", "QLED", "Smart TV", "Electro",100,5, null,catalog, _user);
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
            var item1 = new Item("1", "Televisor", "Samsung", "QLED", "Smart TV", "Electro",100,5, null,catalog, _user);
            var item2 = new Item("2", "Televisor", "Samsung", "QLED", "Smart TV", "Electro",100,5, null,catalog, _user);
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
            var item1 = new Item("1", "Televisor", "Samsung", "QLED", "Smart TV", "Electro",100,5, null,catalog, _user);
            var item2 = new Item("2", "Televisor", "Samsung", "QLED", "Smart TV", "Electro",100,5, null,catalog, _user);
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
        public void AddCluster_DeberiaAgregarClusterCorrectamente()
        {
            var catalogo = new Catalog("Catálogo A", "Descripción");
            var item1 = new Item("1", "Item 1", "Marca", "Modelo", "Desc", "Cat",100,5, null,catalogo, _user);
            var item2 = new Item("2", "Item 2", "Marca", "Modelo", "Desc", "Cat",100,5, null,catalogo, _user);
            var cluster = new Cluster(new List<Item> { item1, item2 });
            catalogo.AddCluster(cluster);

            Assert.IsTrue(catalogo.Clusters.Contains(cluster), "El clúster no fue agregado correctamente al catálogo.");
            Assert.AreEqual(1, catalogo.Clusters.Count, "El catálogo debería tener exactamente un clúster.");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddCluster_ShouldThrowException_WhenClusterIsNull()
        {
            var catalog = new Catalog("Catálogo A", "Descripción");
            catalog.AddCluster(null);
        }
        
        [ExpectedException(typeof(ArgumentException))]
        [TestMethod]
        public void TitleCantBeEmptySpace()
        {
            Catalog catalog = new Catalog(" ","");
        }
        [TestMethod]
        public void AddCluster_ShouldThrow_WhenClusterAlreadyExists()
        {
            var catalog = new Catalog("Catálogo A", "Descripción");
            var item1 = new Item("1", "Item 1", "Marca", "Modelo", "Desc", "Cat", 100, 5, null, catalog, _user);
            var item2 = new Item("2", "Item 2", "Marca", "Modelo", "Desc", "Cat", 100, 5, null, catalog, _user);

            var cluster = new Cluster(new List<Item> { item1, item2 });

            catalog.AddCluster(cluster);

            Assert.ThrowsException<ArgumentException>(() => catalog.AddCluster(cluster));
        }
        [TestMethod]
        public void AddItem_ShouldThrow_WhenItemIsNull()
        {
            var catalog = new Catalog("Electrónica", "Catálogo de electrodomésticos");

            Assert.ThrowsException<ArgumentNullException>(() =>
                catalog.AddItem(null!)
            );
        }
    }
}
