using Domain;
using DTOs;
using Repositories;
using Services;

namespace ServicesTests;

[TestClass]
public class ItemServiceTests
{
    private ItemRepository _itemRepository;
    private ItemService _itemService;
    private Item  _item;
    private Catalog _catalog;

    [TestInitialize]
    public void Initialize()
    {
        _itemRepository = new ItemRepository();
        _itemService = new ItemService(_itemRepository);
        _catalog = new Catalog("Titulo", "Descripcion");
        _itemRepository.Clear();
        _item = new Item(
            "Titulo",
            "Marca",
            "Modelo",
            "Descripcion",
            "Catrgoria",
            _catalog
        );
        _itemRepository.Add(_item);
    }
    [TestMethod]
    public void GetItemByIdShouldReturnItemDto()
    {

        var dto = _itemService.GetItemById(_item.Id);

        Assert.IsNotNull(dto);
        Assert.AreEqual(dto.Title, _item.Title);
    }
    [TestMethod]
    public void GetItemByIdShouldThrowExceptionWhenItemIsNull()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _itemService.GetItemById(1000000));
        
    }
    
    [TestMethod]
    public void GetAllItemsShouldReturnItemDTOList()
    {
        var userList = new List<GetItemDTO>
        {
            new GetItemDTO
            {
                Id = _item.Id,
                Title = _item.Title,
                Brand = _item.Brand,
                Model = _item.Model,
                Category = _item.Category,
                Catalog = _item.Catalog
            }
        };
        var result = _itemService.GetAllItems();

        Assert.IsNotNull(result);
        Assert.AreEqual(userList.Count, result.Count);
    }

}