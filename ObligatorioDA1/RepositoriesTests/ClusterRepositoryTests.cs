using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Tests
{
    [TestClass]
    public class ClusterRepositoryTests
    {
        private ClusterRepository _repo;
        private SqlContext _context;
        private Catalog _catalog;
        private User _user;
        private Item _item1;
        private Item _item2;
        private List<Item> _items; 
            
        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new SqlContext(options);

            _catalog = new Catalog("Electrónica", "TVs y Audio");
            _user = new User("Juan", "Vieites", "JuanDiegoVieites@mail.com", new DateTime(2000, 1, 1), "Password123@", 0);
            _item1 = new Item("1", "TV Samsung", "Samsung", "QLED", "Televisor 55 pulgadas", "Televisores", 1000, 5, null, _catalog, _user);
            _item2 = new Item("2", "TV LG", "LG", "OLED", "Televisor 65 pulgadas", "Televisores", 1200, 3, null, _catalog, _user);
            _items = new List<Item>() { _item1, _item2 };
             _repo = new ClusterRepository(_context);
            _repo.Clear();
        }
        [TestMethod]
        public void GetAll_ShouldReturnEmptyList_WhenNoClustersAdded()
        {
            var result = _repo.GetAll();
            Assert.AreEqual(0, result.Count);
        }
        [TestMethod]
        public void Add_ShouldStoreCluster()
        {
            var cluster = new Cluster(_items);

            _repo.Add(cluster);

            var result = _repo.GetAll();
            Assert.AreEqual(1, result.Count);
        }
        [TestMethod]
        public void Add_ShouldThrow_WhenDuplicateIsNull()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _repo.Add(null));
        }
        [TestMethod]
        public void Clear_ShouldRemoveAllClusters()
        {
            _repo.Add(new Cluster(_items));
            _repo.Add(new Cluster(_items));

            _repo.Clear();

            Assert.AreEqual(0, _repo.GetAll().Count);
        }
        [TestMethod]
        public void Repository_ShouldShareContextBetweenInstances()
        {
            var repo1 = new ClusterRepository(_context);
            var repo2 = new ClusterRepository(_context);

            repo1.Clear();
            repo1.Add(new Cluster(_items));

            var result = repo2.GetAll();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(_item1, result[0].Members[0]);
            Assert.AreEqual(_item2, result[0].Members[1]);
        }
    }
}