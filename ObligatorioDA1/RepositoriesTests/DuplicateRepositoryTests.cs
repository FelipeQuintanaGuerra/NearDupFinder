using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Tests
{
    [TestClass]
    public class DuplicateRepositoryTests
    {
        private DuplicateRepository _repo;
        private SqlContext _context;
        private Catalog _catalog;
        private User _user;
        private Item _item1;
        private Item _item2;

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
            
            _repo = new DuplicateRepository(_context);
            _repo.Clear();
        }
        [TestMethod]
        public void GetAll_ShouldReturnEmptyList_WhenNoDuplicatesAdded()
        {
            var result = _repo.GetAll();
            Assert.AreEqual(0, result.Count);
        }
        [TestMethod]
        public void Add_ShouldStoreDuplicate()
        {
            var duplicate = new Duplicate(_item1, _item2);

            _repo.Add(duplicate);

            var result = _repo.GetAll();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(duplicate, result[0]);
        }
        [TestMethod]
        public void Add_ShouldThrow_WhenDuplicateIsNull()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _repo.Add(null));
        }
        [TestMethod]
        public void Clear_ShouldRemoveAllDuplicates()
        {
            _repo.Add(new Duplicate(_item1, _item2));
            _repo.Add(new Duplicate(_item2, _item1));

            _repo.Clear();

            Assert.AreEqual(0, _repo.GetAll().Count);
        }
        [TestMethod]
        public void Repository_ShouldShareContextBetweenInstances()
        {
            var repo1 = new DuplicateRepository(_context);
            var repo2 = new DuplicateRepository(_context);

            repo1.Clear();
            repo1.Add(new Duplicate(_item1, _item2));

            var result = repo2.GetAll();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(_item1, result[0].Item1);
            Assert.AreEqual(_item2, result[0].Item2);
        }
        [TestMethod]
        public void Remove_ShouldDeleteDuplicate_WhenDuplicateExists()
        {
            var duplicate = new Duplicate(_item1, _item2);
            _repo.Add(duplicate);

            _repo.Remove(duplicate);
            var result = _repo.GetAll();
            Assert.AreEqual(0, result.Count);
        }
        [TestMethod]
        public void Remove_ShouldThrow_WhenDuplicateIsNull()
        {
            Assert.ThrowsException<ArgumentException>(() => _repo.Remove(null));
        }
        [TestMethod]
        public void GetAll_ShouldReturnAllStoredDuplicates()
        {
            var dup1 = new Duplicate(_item1, _item2);
            var dup2 = new Duplicate(_item2, _item1);

            _repo.Add(dup1);
            _repo.Add(dup2);

            var result = _repo.GetAll();

            Assert.AreEqual(2, result.Count);
            CollectionAssert.Contains(result, dup1);
            CollectionAssert.Contains(result, dup2);
        }
    }
    
}