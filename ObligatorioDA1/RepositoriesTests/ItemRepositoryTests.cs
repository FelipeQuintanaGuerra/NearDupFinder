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
    
}