using Domain;
using DTOs;
using Repositories;
using Services;

namespace ServicesTests;

[TestClass]
public class ItemServiceTests
{
    private ItemRepository _itemRepository;
    private CatalogRepository _catalogRepository;
    private ItemService _itemService;
    private Item _item;
    private Catalog _catalog;

    [TestInitialize]
    public void Initialize()
    {
        _itemRepository = new ItemRepository();
        _catalogRepository = new CatalogRepository();
        _itemService = new ItemService(_itemRepository, _catalogRepository);
        _catalog = new Catalog("Titulo", "Descripcion");
        _itemRepository.Clear();
        _item = new Item(
            "AB100",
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
        Assert.ThrowsException<ArgumentNullException>(() => _itemService.GetItemById("1000000"));

    }

    [TestMethod]
    public void GetAllItemsShouldReturnItemDTOList()
    {
        var ItemList = new List<GetItemDTO>
        {
            new GetItemDTO
            {
                Id = _item.Id,
                Title = _item.Title,
                Brand = _item.Brand,
                Model = _item.Model,
                Description = _item.Description,
                Category = _item.Category,
                Catalog = _item.Catalog
            }
        };
        var result = _itemService.GetAllItems();

        Assert.IsNotNull(result);
        Assert.AreEqual(ItemList.Count, result.Count);
    }

    [TestMethod]
    public void UpdateItemWithValidDataUpdatesItem()
    {
        var dto = new UpdateItemDTO
        {
            Id = "1",
            Title = "TituloUpdateado",
            Brand = "MarcaUpdateada",
            Model = "UpdatedModel",
            Description = "UpdatedDescription",
            Category = "CategoriaUpdateada",
            Catalog = _catalog
        };

        var updatedItem = _itemService.UpdateItem(dto, _item.Id);

        Assert.IsNotNull(updatedItem);
        Assert.AreEqual(dto.Title, updatedItem.Title);
        Assert.AreEqual(dto.Brand, updatedItem.Brand);
        Assert.AreEqual(dto.Model, updatedItem.Model);
        Assert.AreEqual(dto.Category, updatedItem.Category);
    }

    [TestMethod]
    public void UpdateItemWithNonExistentItemThrowsException()
    {
        var dto = new UpdateItemDTO
        {
            Id = "1",
            Title = "TituloUpdateado",
            Brand = "MarcaUpdateada",
            Model = "UpdatedModel",
            Description = "UpdatedDescription",
            Category = "CategoriaUpdateada",
            Catalog = _catalog
        };
        Assert.ThrowsException<ArgumentNullException>(() => _itemService.UpdateItem(dto, "10000"));
    }

    [TestMethod]
    public void CreateItemWithValidDataAddsItemToRepository()
    {
        _catalogRepository.Add(_catalog);
        
        var dto = new CreateItemDTO
        {
            Id = "10",
            Title = "Title",
            Brand = "Brand",
            Model = "Model",
            Description = "Description",
            Category = "Category",
            Catalog = _catalog
        };

        _itemService.CreateItem(dto);

        var items = _itemRepository.GetAll();
        Assert.AreEqual(2, items.Count);
        var newItem = items.FirstOrDefault(u => u.Id == dto.Id);
        Assert.IsNotNull(newItem);
        Assert.AreEqual(dto.Title, newItem.Title);
        Assert.AreEqual(dto.Brand, newItem.Brand);
        Assert.AreEqual(dto.Model, newItem.Model);
        Assert.AreEqual(dto.Description, newItem.Description);
    }
    [TestMethod]
    public void CreateItemWithExistingItemIdThrowsException()
    {
        var dto = new CreateItemDTO
        {
            Id = "AB100",
            Title = "Title",
            Brand = "Brand",
            Model = "Model",
            Description = "Description",
            Category = "Category",
            Catalog = _catalog
        };

        Assert.ThrowsException<ArgumentException>(() => _itemService.CreateItem(dto));


    }
    
    [TestMethod]
    public void DeleteItemDeletesItemCorrectly()
    {
        _itemService.DeleteItem(_item.Id);
        var allItems = _itemService.GetAllItems();
        Assert.IsFalse(allItems.Any(u => u.Id == _item.Id));
    }
    [TestMethod]
    public void DeleteItemWithInvalidIdThrowsException()
    {
        Assert.ThrowsException<ArgumentException>(() => _itemService.DeleteItem(null));
    }
    [TestMethod]
    public void ImportCsvAddsItemsToRepository()
    {
        _itemRepository.Clear();
        string csv = "../../../CSVTest.csv";

        _itemService.ImportCsv(csv);
        
        var items = _itemRepository.GetAll();
        Assert.AreEqual(2, items.Count);
        Assert.AreEqual("TV", items[0].Title);
        Assert.AreEqual("Heladera", items[1].Title);
    }
    
    [TestMethod]
    public void ItemService_CreateItem_AddsItemToCatalog()
    {
        _catalogRepository.Add(_catalog);
        CreateItemDTO item = new CreateItemDTO(){
            Id = "10000",
            Title="Titulo de item",
            Brand="Marca de item",
            Model="Modelo de item",
            Description = "Descripcion de item",
            Category = "Categoria de item",
            Catalog = _catalog
        };
        _itemService.CreateItem(item);
        
        Catalog catalogFromRepo = _catalogRepository.GetCatalogByTitle(_catalog.Title);
        Assert.AreEqual(1, catalogFromRepo.Items.Count);
        Assert.AreEqual(item.Id, catalogFromRepo.Items.First().Id);
        Assert.AreEqual(item.Title, catalogFromRepo.Items.First().Title);
        Assert.AreSame(catalogFromRepo, catalogFromRepo.Items.First().Catalog);
    }
    
    [TestMethod]
    public void ItemService_DeleteItem_RemovesItemFromCatalog()
    {
        _catalogRepository.Add(_catalog);
        CreateItemDTO item = new CreateItemDTO(){
            Id = "1000",
            Title="Titulo de item",
            Brand="Marca de item",
            Model="Modelo de item",
            Description = "Descripcion de item",
            Category = "Categoria de item",
            Catalog = _catalog
        };
        _itemService.CreateItem(item);
        _itemService.DeleteItem(item.Id);
        Catalog catalogFromRepo = _catalogRepository.GetCatalogByTitle(_catalog.Title);
        List<Item> emptyItemList = new List<Item>();
        Assert.AreEqual(0, catalogFromRepo.Items.Count);
        Assert.AreEqual(catalogFromRepo.Items, emptyItemList);
    }
}