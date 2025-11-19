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
            _user = new User(
                "Juan Diego",
                "Vieites",
                "JuanDiegoVieites@mail.com",
                new DateTime(2000, 1, 1),
                "Password123@",
                0
            );

            _item1 = new Item(
                "1",
                "TV Samsung",
                "Samsung",
                "QLED",
                "Televisor 55 pulgadas",
                "Televisores",
                1000,
                5,
                null,
                _catalog,
                _user
            );

            _item2 = new Item(
                "2",
                "TV LG",
                "LG",
                "OLED",
                "Televisor 65 pulgadas",
                "Televisores",
                1200,
                3,
                null,
                _catalog,
                _user
            );

            if (_context.Catalogs != null)
                _context.Catalogs.Add(_catalog);
            if (_context.Items != null)
                _context.Items.AddRange(_item1, _item2);
            if (_context.Users != null)
                _context.Users.Add(_user);

            _context.SaveChanges();

            _repo = new DuplicateRepository(_context);
            _repo.Clear();
        }
    }
}