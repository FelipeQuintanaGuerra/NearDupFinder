using Domain;
using DTOs;
using Logging;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Services;

namespace ServicesTests;

[TestClass]
public class ItemServiceTests
{
    private SqlContext _context;
    private ItemRepository _itemRepository;
    private CatalogRepository _catalogRepository;
    private ItemService _itemService;
    private Item _item;
    private Catalog _catalog;
    private AuditLogger _auditLogger;
    private SessionRepository _sessionRepository;
    private GetUserDTO _user;
    private UserProvider _userProvider;

    [TestInitialize]
    public void Initialize()
    {
        _user = new GetUserDTO()
        {
            Name = "UserName",
            IsAdmin = true,
            IsReviewer = true
        };

        _sessionRepository = new SessionRepository();
        _sessionRepository.SetCurrentUser(_user);
        _userProvider = new UserProvider(_sessionRepository);
        _auditLogger = new AuditLogger(_userProvider);

        var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
        optionBuilder.UseInMemoryDatabase(Guid.NewGuid().ToString());
        _context = new SqlContext(optionBuilder.Options);

        _context.Items.RemoveRange(_context.Items);
        _context.Catalogs.RemoveRange(_context.Catalogs);
        _context.SaveChanges();

        _itemRepository = new ItemRepository(_context);
        _catalogRepository = new CatalogRepository(_context);

        _itemService = new ItemService(_itemRepository, _catalogRepository, _auditLogger);

        _catalog = new Catalog("Titulo", "Descripcion");
        _catalogRepository.Add(_catalog);

        _item = new Item(
            "AB100",
            "Titulo",
            "Marca",
            "Modelo",
            "Descripcion",
            "Categoria",
            100,
            5,
            null,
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
        var ItemList = new List<ItemDTO>
        {
            ItemDTO.FromEntity(_item)
        };
        var result = _itemService.GetAllItems();

        Assert.IsNotNull(result);
        Assert.AreEqual(ItemList.Count, result.Count);
    }

    [TestMethod]
    public void UpdateItemWithValidDataUpdatesItem()
    {
        var dto = new ItemDTO
        {
            Id = "1",
            Title = "TituloUpdateado",
            Brand = "MarcaUpdateada",
            Model = "UpdatedModel",
            Description = "UpdatedDescription",
            Category = "CategoriaUpdateada",
            Price = 300,
            Stock = 10,
            ImageBase64 = null,
            Catalog = _catalog
        };

        _itemService.UpdateItem(dto, _item.Id);

        Assert.AreEqual(dto.Title, _item.Title);
        Assert.AreEqual(dto.Brand, _item.Brand);
        Assert.AreEqual(dto.Model, _item.Model);
        Assert.AreEqual(dto.Category, _item.Category);
        Assert.AreEqual(dto.Description, _item.Description);
        Assert.AreEqual(dto.Price, _item.Price);
        Assert.AreEqual(dto.Stock, _item.Stock);
        Assert.AreEqual(dto.ImageBase64, _item.ImageBase64);
        Assert.AreEqual(dto.Catalog.Title, _item.Catalog.Title);
    }

    [TestMethod]
    public void UpdateItemWithNonExistentItemThrowsException()
    {
        var dto = new ItemDTO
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
        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);

        var dto = new ItemDTO
        {
            Id = "10",
            Title = "Title",
            Brand = "Brand",
            Model = "Model",
            Description = "Description",
            Category = "Category",
            Price = 100,
            Stock = 7,
            ImageBase64 = null,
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
        Assert.AreEqual(dto.Price, newItem.Price);
        Assert.AreEqual(dto.Stock, newItem.Stock);
        Assert.AreEqual(dto.ImageBase64, newItem.ImageBase64);
    }

    [TestMethod]
    public void CreateItemWithExistingItemIdThrowsException()
    {
        var dto = new ItemDTO
        {
            Id = "AB100",
            Title = "Title",
            Brand = "Brand",
            Model = "Model",
            Description = "Description",
            Category = "Category",
            Price = 300,
            Stock = 10,
            ImageBase64 = null,
            Catalog = _catalog
        };

        Assert.ThrowsException<ArgumentException>(() => _itemService.CreateItem(dto));
    }
    
    [TestMethod]
    public void DeleteItemDeletesItemCorrectly()
    {
        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);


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
        string csvPath = "../../../CSVTest.csv";
        string csvContent = File.ReadAllText(csvPath);
        _itemService.ImportCsvFromContent(csvContent);
        
        var items = _itemRepository.GetAll();
        Assert.AreEqual(3, items.Count);
        Assert.AreEqual("TV", items[0].Title);
        Assert.AreEqual("Heladera", items[1].Title);
    }
    
    [TestMethod]
    public void ItemService_CreateItem_AddsItemToCatalog()
    {
        _catalog = new Catalog("CatalogoNuevo", "Descripcion");
        _catalogRepository.Add(_catalog);
        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);

        ItemDTO item = new ItemDTO(){
            Id = "10000",
            Title = "Titulo de item",
            Brand = "Marca de item",
            Model = "Modelo de item",
            Description = "Descripcion de item",
            Category = "Categoria de item",
            Price = 100,
            Stock = 6,
            ImageBase64 = null,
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
        var newCatalog = new Catalog("CatalogoVacio", "Desc");
        _catalogRepository.Add(newCatalog);
        newCatalog = _catalogRepository.GetCatalogByTitle(newCatalog.Title);

        ItemDTO item = new ItemDTO(){
            Id = "1000",
            Title = "Titulo de item",
            Brand = "Marca de item",
            Model = "Modelo de item",
            Description = "Descripcion de item",
            Category = "Categoria de item",
            Price = 100,
            Stock = 6,
            ImageBase64 = null,
            Catalog = newCatalog
        };

        _itemService.CreateItem(item);
        _itemService.DeleteItem(item.Id);

        Catalog catalogFromRepo = _catalogRepository.GetCatalogByTitle(newCatalog.Title);

        Assert.AreEqual(0, catalogFromRepo.Items.Count);
    }

    [TestMethod]
    public void UpdateItem_ShouldAddDuplicate_WhenSimilarityIsHigh()
    {
        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);

        var existingItem = new Item(
            "EX100",
            "TV Samsung",
            "Samsung",
            "QLED",
            "Smart TV 55",
            "Televisores",
            100,
            5,
            null,
            _catalog
        );

        _catalog.AddItem(existingItem);
        _itemRepository.Add(existingItem);

        var dto = new ItemDTO
        {
            Id = _item.Id,
            Title = "TV Samsung",
            Brand = "Samsung",
            Model = "QLED",
            Description = "Smart TV 55",
            Category = "Televisores",
            Price = 30,
            Stock = 7,
            ImageBase64 = null,
            Catalog = _catalog
        };

        _itemService.UpdateItem(dto, _item.Id);

        var catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);
        Assert.AreEqual(1, catalog.Duplicates.Count, "Debería haberse agregado un duplicado por similitud alta.");
        Assert.AreEqual(_item.Id, catalog.Duplicates.First().Item1.Id);
    }

    [TestMethod]
    public void UpdateItem_ShouldNotAddDuplicate_WhenSimilarityIsLow()
    {
        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);

        var existingItem = new Item(
            "EX200",
            "Microondas LG",
            "LG",
            "HeatX",
            "Microondas rápido",
            "Cocina",
            100,
            5,
            null,
            _catalog
        );

        _catalog.AddItem(existingItem);
        _itemRepository.Add(existingItem);

        var dto = new ItemDTO
        {
            Id = _item.Id,
            Title = "Televisor Samsung QLED",
            Brand = "Samsung",
            Model = "QLED",
            Description = "Televisor 55 pulgadas",
            Category = "Televisores",
            Price = 200,
            Stock = 7,
            ImageBase64 = null,
            Catalog = _catalog
        };

        _itemService.UpdateItem(dto, _item.Id);

        var catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);
        Assert.AreEqual(0, catalog.Duplicates.Count, "No debería haberse agregado un duplicado por similitud baja.");
    }


    [TestMethod]
    public void UpdateItem_ShouldHandleSelfInCatalogWithoutError()
    {
        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);
        
        var dto = new ItemDTO
        {
            Id = _item.Id,
            Title = "TV Actualizada",
            Brand = "Samsung",
            Model = "QLED",
            Description = "Smart TV actualizada",
            Category = "Televisores",
            Price = 100,
            Stock = 7,
            ImageBase64 = null,
            Catalog = _catalog
        };

        _itemService.UpdateItem(dto, _item.Id);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void ItemService_NullItemRepositoryThrowsException()
    {
        _itemService = new ItemService(null,_catalogRepository,_auditLogger);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void ItemService_NullCatalogRepositoryThrowsException()
    {
        _itemService = new ItemService(_itemRepository,null,_auditLogger);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void ItemService_NullAuditLoggerThrowsException()
    {
        _itemService = new ItemService(_itemRepository,_catalogRepository,null);
    }
    
    [TestMethod]
    public void ItemService_DeleteItem_LogsCorrectly()
    {
        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);

        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title = "TituloItem",
            Brand = "MarcaItem",
            Model = "ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 100,
            Stock = 3,
            ImageBase64 = null,
            Catalog = _catalog
        };

        _itemService.CreateItem(_itemDTO);
        _itemService.DeleteItem(_itemDTO.Id);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(3, logs.Count);
        Assert.IsTrue(logs[2].Contains("Eliminacion de item"));
        Assert.IsTrue(logs[2].Contains(_itemDTO.Id));
        Assert.IsTrue(logs[2].Contains(_itemDTO.Title));
        Assert.IsTrue(logs[2].Contains(_itemDTO.Catalog.Title));
    }

    [TestMethod]
    public void ItemService_CreateItem_LogsCorrectly()
    {
        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);

        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title = "TituloItem",
            Brand = "MarcaItem",
            Model = "ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 100,
            Stock = 3,
            ImageBase64 = null,
            Catalog = _catalog
        };

        _itemService.CreateItem(_itemDTO);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2, logs.Count);
        Assert.IsTrue(logs[0].Contains("Creacion de item"));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Id));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Title));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Brand));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Model));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Description));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Category));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Price.ToString()));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Stock.ToString()));
        Assert.IsTrue(logs[0].Contains("Sin imagen"));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Catalog.Title));
    }
 
    [TestMethod]
    public void ItemService_CreateItem_LogsDuplicateDetectionCorrectly()
    {
        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);

        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title = "TituloItem",
            Brand = "MarcaItem",
            Model = "ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 100,
            Stock = 2,
            ImageBase64 = null,
            Catalog = _catalog
        };

        _itemService.CreateItem(_itemDTO);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2, logs.Count);
        Assert.IsTrue(logs[1].Contains("Deteccion automatica de duplicados"));
        Assert.IsTrue(logs[1].Contains(_itemDTO.Id));
        Assert.IsTrue(logs[1].Contains(_itemDTO.Title));
        Assert.IsTrue(logs[1].Contains(_itemDTO.Catalog.Title));
        Assert.IsTrue(logs[1].Contains("Duracion:"));
        Assert.IsTrue(logs[1].Contains("Comparaciones:"));
        Assert.IsTrue(logs[1].Contains("Posibles duplicados:"));
    }

    [TestMethod]
    public void ItemService_UpdateItem_LogsCorrectly()
    {
        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);

        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title = "TituloItem",
            Brand = "MarcaItem",
            Model = "ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 200,
            Stock = 9,
            ImageBase64 = null,
            Catalog = _catalog
        };

        _itemService.UpdateItem(_itemDTO, _item.Id);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2, logs.Count);
        Assert.IsTrue(logs[0].Contains("Modificacion de item"));
        Assert.IsTrue(logs[0].Contains(_item.Title));
        Assert.IsTrue(logs[0].Contains(_item.Brand));
        Assert.IsTrue(logs[0].Contains(_item.Model));
        Assert.IsTrue(logs[0].Contains(_item.Description));
        Assert.IsTrue(logs[0].Contains(_item.Category));
        Assert.IsTrue(logs[0].Contains(_item.Price.ToString()));
        Assert.IsTrue(logs[0].Contains(_item.Stock.ToString()));
        Assert.IsTrue(logs[0].Contains(_item.Catalog.Title));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Title));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Brand));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Model));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Description));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Category));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Price.ToString()));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Stock.ToString()));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Catalog.Title));
    }
    
    [TestMethod]
    public void ItemService_UpdateItem_LogsDuplicateDetectionCorrectly()
    {
        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);

        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title = "TituloItem",
            Brand = "MarcaItem",
            Model = "ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 200,
            Stock = 9,
            ImageBase64 = null,
            Catalog = _catalog
        };

        _itemService.UpdateItem(_itemDTO, _item.Id);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2, logs.Count);
        Assert.IsTrue(logs[1].Contains("Deteccion automatica de duplicados"));
        Assert.IsTrue(logs[1].Contains(_item.Id));
        Assert.IsTrue(logs[1].Contains(_itemDTO.Title));
        Assert.IsTrue(logs[1].Contains(_itemDTO.Catalog.Title));
        Assert.IsTrue(logs[1].Contains("Duracion:"));
        Assert.IsTrue(logs[1].Contains("Comparaciones:"));
        Assert.IsTrue(logs[1].Contains("Posibles duplicados:"));
    }
    
    [TestMethod]
    public void ItemService_CreateItem_ValidImageDoesNotLogImageDetails()
    {
        string testImagePath = "../../../testImage.txt";
        File.WriteAllText(testImagePath, "image data");

        _catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);

        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title = "TituloItem",
            Brand = "MarcaItem",
            Model = "ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 100,
            Stock = 3,
            ImageBase64 = testImagePath,
            Catalog = _catalog
        };

        _itemService.CreateItem(_itemDTO);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2, logs.Count);
        Assert.IsTrue(logs[0].Contains("Creacion de item"));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Id));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Title));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Brand));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Model));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Description));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Category));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Price.ToString()));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Stock.ToString()));
        Assert.IsTrue(!logs[0].Contains("Sin imagen"));
        Assert.IsTrue(logs[0].Contains(_itemDTO.Catalog.Title));
    }
}