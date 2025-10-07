namespace RepositoriesTests;
using Domain;
using Repositories;

[TestClass]
public class ItemRepositoryTests
{
    private ItemRepository _repo;
    private Catalog _catalog;
    private Item _item;

    [TestInitialize]
    public void Initializer()
    {
        _repo = new ItemRepository();
        _repo.Clear();

        _catalog = new Catalog("Electro", "Catálogo de prueba");
        _item = new Item("TV", "Samsung", "QLED", "Smart TV", "Electro", _catalog);
    }

    [TestMethod]
    public void Add_ShuldStoreItem()
    {
        _repo.Add(_item);
        var result = _repo.GetAll();
        
        Assert.AreEqual(1,result.Count);
        Assert.AreEqual(_item.Id, result.First().Id);
    }

    [TestMethod]
    public void GetById_ShouldReturnItem_WhenExists()
    {
        _repo.Add(_item);
        var res = _repo.GetById(_item.Id);
        Assert.AreEqual(_item.Id, res);
        Assert.IsNotNull(res);
        Assert.AreEqual(_item.Id, res.Id);
    }
    
    [TestMethod]
    public void GetById_ShouldReturnNull_WhenItemDoesNotExist()
    {
        var result = _repo.GetById(999);
        Assert.IsNull(result);
    }
}