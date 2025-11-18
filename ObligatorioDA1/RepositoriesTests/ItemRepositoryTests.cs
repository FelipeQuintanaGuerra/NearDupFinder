using Domain;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace RepositoriesTests;

[TestClass]
public class ItemRepositoryTests
{
    private SqlContext _context;
    private ItemRepository _repo;
    private Catalog _catalog;
    private Item _item;

    [TestInitialize]
    public void Initializer()
    {
        var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
        optionBuilder.UseInMemoryDatabase("TestDB");
        _context = new SqlContext(optionBuilder.Options);

        _context.Items.RemoveRange(_context.Items);
        _context.SaveChanges();

        _repo = new ItemRepository(_context);

        _catalog = new Catalog("Electro", "Catálogo de prueba");
        _item = new Item(null, "TV", "Samsung", "QLED", "Smart TV", "Electro", 100, 5, null, _catalog);
    }

    [TestMethod]
    public void Add_ShuldStoreItem()
    {
        _repo.Add(_item);
        var result = _repo.GetAll();

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(_item.Id, result.First().Id);
    }

    [TestMethod]
    public void GetById_ShouldReturnItem_WhenExists()
    {
        _repo.Add(_item);
        var res = _repo.GetById(_item.Id);
        Assert.IsNotNull(res);
        Assert.AreEqual(_item.Id, res.Id);
    }
    
    [TestMethod]
    public void GetById_ShouldReturnNull_WhenItemDoesNotExist()
    {
        var result = _repo.GetById("999");
        Assert.IsNull(result);
    }

    [TestMethod]
    public void RemoveById_ShouldDeleteItem()
    {
        _repo.Add(_item);
        _repo.RemoveById(_item.Id);
        var result = _repo.GetAll();
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void RemoveById_ShouldThrow_WhenItemNotFound()
    {
        Assert.ThrowsException<ArgumentException>(() => _repo.RemoveById("999"));
    }

    [TestMethod]
    public void Exists_ShouldReturnTrue_WhenItemExists()
    {
        _repo.Add(_item);
        var exists = _repo.Exists(_item.Id);
        Assert.IsTrue(exists);
    }

    [TestMethod]
    public void Exists_ShouldReturnFalse_WhenItemDoesNotExist()
    {
        var exists = _repo.Exists("999");
        Assert.IsFalse(exists);
    }
    
    [TestMethod]
    public void Update_ShouldThrow_WhenItemIsNull()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _repo.Update(null));
    }

    [TestMethod]
    public void GetItemsByCatalogTitle_ShouldReturnOnlyItemsFromGivenCatalog()
    {
        var otherCatalog = new Catalog("Hogar", "Artículos para el hogar");

        var item2 = new Item(null, "Heladera", "LG", "Frost", "Doble puerta", "Frio", 100, 5, null, _catalog);
        var item3 = new Item(null, "Silla", "Ikea", "Basic", "Silla de madera", "Muebles", 100, 5, null, otherCatalog);

        _repo.Add(_item);
        _repo.Add(item2);
        _repo.Add(item3);

        var result = _repo.GetItemsByCatalogTitle("Electro");

        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(result.Contains(_item));
        Assert.IsTrue(result.Contains(item2));
        Assert.IsFalse(result.Contains(item3));
    }
    
    [TestMethod]
    public void Update_ShouldThrow_WhenItemDoesNotExist()
    {
        var nonExistingItem = new Item(null, "TV", "Samsung", "QLED", "Smart TV", "Electro", 100, 5, null, _catalog);

        Assert.ThrowsException<ArgumentException>(() => _repo.Update(nonExistingItem));
    }

    [TestMethod]
    public void Update_ShouldModifyExistingItem()
    {
        _repo.Add(_item);

        var updatedItem = new Item(_item.Id, "Heladera", "LG", "Cool", "Doble puerta", "Hogar", 100, 5, null, _catalog);

        _repo.Update(updatedItem);

        var result = _repo.GetById(_item.Id);

        Assert.AreEqual("Heladera", result.Title);
        Assert.AreEqual("LG", result.Brand);
        Assert.AreEqual("Cool", result.Model);
        Assert.AreEqual("Doble puerta", result.Description);
        Assert.AreEqual("Hogar", result.Category);
    }
}
