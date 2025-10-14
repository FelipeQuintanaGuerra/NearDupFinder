using Domain;
using Repositories;

namespace DomainTests
{
    [TestClass]
    public class ClusterRepositoryTests
    {
        private ClusterRepository _repository;
        private Cluster _clusterA;
        private Cluster _clusterB;
        private Catalog _catalog;
        private Item _item1;
        private Item _item2;
        private Item _item3;

        [TestInitialize]
        public void SetUp()
        {
            _repository = new ClusterRepository();
            _catalog = new Catalog("Electrónica", "TVs y Audio");

            _item1 = new Item("1", "TV Samsung", "Samsung", "Q90", "Smart TV 55\"", "Televisores", _catalog);
            _item2 = new Item("2", "Televisor Samsung Q90", "Samsung", "Q90", "Televisor 55 pulgadas", "Televisores",
                _catalog);
            _item3 = new Item("3", "TV LG OLED", "LG", "C1", "OLED 55 pulgadas", "Televisores", _catalog);

            _clusterA = new Cluster(new List<Item> { _item1, _item2 });
            _clusterB = new Cluster(new List<Item> { _item3 });
        }

        [TestMethod]
        public void Add_ShouldStoreCluster_WhenValid()
        {
            _repository.Add(_clusterA);

            var all = _repository.GetAll();

            Assert.AreEqual(1, all.Count);
            Assert.AreEqual(_clusterA, all.First());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Add_ShouldThrow_WhenClusterIsNull()
        {
            _repository.Add(null!);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Add_ShouldThrow_WhenClusterAlreadyExists()
        {
            _repository.Add(_clusterA);
            _repository.Add(_clusterA);
        }
        [TestMethod]
        public void GetAll_ShouldReturnAllClusters()
        {
            _repository.Add(_clusterA);
            _repository.Add(_clusterB);

            var all = _repository.GetAll();

            Assert.AreEqual(2, all.Count);
            Assert.IsTrue(all.Contains(_clusterA));
            Assert.IsTrue(all.Contains(_clusterB));
        }
        [TestMethod]
        public void GetById_ShouldReturnCorrectCluster_WhenExists()
        {
            _clusterA.Id = 1;
            _clusterB.Id = 2;
            _repository.Add(_clusterA);
            _repository.Add(_clusterB);

            var result = _repository.GetById(2);

            Assert.IsNotNull(result);
            Assert.AreEqual(_clusterB, result);
        }

        [TestMethod]
        public void GetById_ShouldReturnNull_WhenClusterDoesNotExist()
        {
            _clusterA.Id = 1;
            _repository.Add(_clusterA);

            var result = _repository.GetById(999);

            Assert.IsNull(result);
        }
        [TestMethod]
        public void Clear_ShouldRemoveAllClusters()
        {
            _repository.Add(_clusterA);
            _repository.Add(_clusterB);

            _repository.Clear();

            Assert.AreEqual(0, _repository.GetAll().Count);
        }    
        
    }
}