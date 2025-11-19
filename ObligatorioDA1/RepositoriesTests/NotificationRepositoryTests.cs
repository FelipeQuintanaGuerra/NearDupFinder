using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Tests
{
    [TestClass]
    public class NotificationRepositoryTests
    {
        private NotificationRepository _repo;
        private User _user;
        private SqlContext _context;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) 
                .Options;

            _context = new SqlContext(options);

            _user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000,1,1), "Password123@", 0);
            _repo = new NotificationRepository(_context);
            _repo.Clear();
        }

        [TestMethod]
        public void GetAll_ShouldReturnEmptyList_WhenNoNotificationsAdded()
        {
            var result = _repo.GetAll();
           Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void Add_ShouldStoreNotification()
        {
            var notification = new Notification(_user, "Test message");
            _repo.Add(notification);
            var result = _repo.GetAll();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Test message", result[0].Message);
            Assert.IsFalse(result[0].IsRead);
        }

        [TestMethod]
        public void Add_ShouldStoreMultipleNotifications()
        {
            var n1 = new Notification(_user, "N1");
            var n2 = new Notification(_user, "N2");

            _repo.Add(n1);
            _repo.Add(n2);

            var result = _repo.GetAll();
            Assert.AreEqual(2, result.Count);
            CollectionAssert.Contains(result, n1);
            CollectionAssert.Contains(result, n2);
        }

        [TestMethod]
        public void Clear_ShouldRemoveAllNotifications()
        {
            _repo.Add(new Notification (_user, "N1"));
            _repo.Add(new Notification (_user, "N2"));

            _repo.Clear();
            Assert.AreEqual(0, _repo.GetAll().Count);
        }

        [TestMethod]
        public void Repository_ShouldShareStaticListBetweenInstances()
        {
            var repo1 = new NotificationRepository(_context);
            var repo2 = new NotificationRepository(_context);

            repo1.Clear();
            repo1.Add(new Notification (_user, "Shared"));

            var result = repo2.GetAll();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Shared", result[0].Message);
        }
    }
}
