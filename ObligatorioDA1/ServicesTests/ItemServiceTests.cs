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
    private DuplicateRepository _duplicateRepository;
    private GetUserDTO _userDto;
    private UserProvider _userProvider;
    private User _user;

    [TestInitialize]
    public void Initialize()
    {
        _userDto = new GetUserDTO()
        {
            Name="UserName",
            IsAdmin=true,
            IsReviewer = true
        };
        _sessionRepository = new SessionRepository();
        _sessionRepository.SetCurrentUser(_userDto);
        _userProvider = new UserProvider(_sessionRepository);
        _auditLogger = new AuditLogger(_userProvider);

        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _context.Catalogs.RemoveRange(_context.Catalogs);
        _context.SaveChanges();
        _catalogRepository = new CatalogRepository(_context);
        _itemRepository = new ItemRepository(_context);
        _duplicateRepository = new DuplicateRepository(_context);
        _itemService = new ItemService(_itemRepository, _catalogRepository,_auditLogger, _duplicateRepository);
        _catalog = new Catalog("Titulo", "Descripcion");
        _itemRepository.Clear();
        _user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000,1,1), "Password123@", 0);
        _item = new Item(
            "AB100",
            "Titulo",
            "Marca",
            "Modelo",
            "Descripcion",
            "Catrgoria",
            100,
            5,
            null,
            _catalog, 
            _user);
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
            Catalog = _catalog,
            Creator = _user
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
        _itemService.ImportCsvFromContent(csvContent, _user);
        
        var items = _itemRepository.GetAll();
        Assert.AreEqual(3, items.Count);
        Assert.AreEqual("TV", items[0].Title);
        Assert.AreEqual("Heladera", items[1].Title);
    }
    [TestMethod]
    public void ItemService_CreateItem_AddsItemToCatalog()
    {
        ItemDTO item = new ItemDTO(){
            Id = "10000",
            Title="Titulo de item",
            Brand="Marca de item",
            Model="Modelo de item",
            Description = "Descripcion de item",
            Category = "Categoria de item",
            Price = 100,
            Stock = 6,
            ImageBase64 = null,
            Catalog = _catalog,
            Creator = _user            
        };
        _itemService.CreateItem(item);
        
        Catalog catalogFromRepo = _catalogRepository.GetCatalogByTitle(_catalog.Title);
        Assert.AreEqual(2, catalogFromRepo.Items.Count);
        Assert.AreEqual(item.Id, catalogFromRepo.Items.Last().Id);
        Assert.AreEqual(item.Title, catalogFromRepo.Items.Last().Title);
        Assert.AreSame(catalogFromRepo, catalogFromRepo.Items.Last().Catalog);
    }
    
    [TestMethod]
    public void ItemService_DeleteItem_RemovesItemFromCatalog()
    {
        
        ItemDTO item = new ItemDTO(){
            Id = "1000",
            Title="Titulo de item",
            Brand="Marca de item",
            Model="Modelo de item",
            Description = "Descripcion de item",
            Category = "Categoria de item",
            Price = 100,
            Stock = 6,
            ImageBase64 = null,
            Catalog = _catalog,
            Creator = _user
        };
        _itemService.CreateItem(item);
        _itemService.DeleteItem(item.Id);
        Catalog catalogFromRepo = _catalogRepository.GetCatalogByTitle(_catalog.Title);
        Assert.AreEqual(1, catalogFromRepo.Items.Count);
    }
    
    [TestMethod]
    public void UpdateItem_ShouldAddDuplicate_WhenSimilarityIsHigh()
    {
        var existingItem = new Item("EX100", "TV Samsung", "Samsung", "QLED", "Smart TV 55", "Televisores",100,5, null,_catalog, _user);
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
            Catalog = _catalog,
            Creator = _user
        };

        _itemService.UpdateItem(dto, _item.Id);

        var catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);
        Assert.AreEqual(1, catalog.Duplicates.Count, "Debería haberse agregado un duplicado por similitud alta.");
        Assert.AreEqual(_item.Id, catalog.Duplicates.First().Item1.Id);
    }

    [TestMethod]
    public void UpdateItem_ShouldNotAddDuplicate_WhenSimilarityIsLow()
    {
        var existingItem = new Item("EX200", "Microondas LG", "LG", "HeatX", "Microondas rápido", "Cocina",100,5,null, _catalog, _user);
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
            Catalog = _catalog,
            Creator = _user
        };

        _itemService.UpdateItem(dto, _item.Id);

        var catalog = _catalogRepository.GetCatalogByTitle(_catalog.Title);
        Assert.AreEqual(0, catalog.Duplicates.Count, "No debería haberse agregado un duplicado por similitud baja.");
    }

    [TestMethod]
    public void UpdateItem_ShouldHandleSelfInCatalogWithoutError()
    {
        _catalog.AddItem(_item);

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
            Catalog = _catalog,
            Creator = _user
        };

        _itemService.UpdateItem(dto, _item.Id);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void ItemService_NullItemRepositoryThrowsException()
    {
        _itemService = new ItemService(null,_catalogRepository,_auditLogger, _duplicateRepository);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void ItemService_NullCatalogRepositoryThrowsException()
    {
        _itemService = new ItemService(_itemRepository,null,_auditLogger, _duplicateRepository);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void ItemService_NullAuditLoggerThrowsException()
    {
        _itemService = new ItemService(_itemRepository,_catalogRepository,null, _duplicateRepository);
    }
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void ItemService_NullDuplicateRepositoryThrowsException()
    {
        _itemService = new ItemService(_itemRepository, _catalogRepository, _auditLogger, null);
    }
    
    [TestMethod]
    public void ItemService_DeleteItem_LogsCorrectly()
    {
        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title="TituloItem",
            Brand="MarcaItem",
            Model="ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 100,
            Stock = 3,
            ImageBase64 = null,
            Catalog = _catalog,
            Creator = _user
        };
        _itemService.CreateItem(_itemDTO);
        _itemService.DeleteItem(_itemDTO.Id);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(3,logs.Count);
        Assert.IsTrue(logs[2].Contains("Eliminacion de item"));
        Assert.IsTrue(logs[2].Contains(_itemDTO.Id));
        Assert.IsTrue(logs[2].Contains(_itemDTO.Title));
        Assert.IsTrue(logs[2].Contains(_itemDTO.Catalog.Title));
    }
    
    [TestMethod]
    public void ItemService_CreateItem_LogsCorrectly()
    {
        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title="TituloItem",
            Brand="MarcaItem",
            Model="ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 100,
            Stock = 3,
            ImageBase64 = null,
            Catalog = _catalog,
            Creator = _user
        };
        _itemService.CreateItem(_itemDTO);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2,logs.Count);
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
        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title="TituloItem",
            Brand="MarcaItem",
            Model="ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 100,
            Stock = 2,
            ImageBase64 = null,
            Catalog = _catalog,
            Creator = _user
        };
        _itemService.CreateItem(_itemDTO);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2,logs.Count);
        Assert.IsTrue(logs[1].Contains("Deteccion automatica de duplicados"));
        Assert.IsTrue(logs[1].Contains(_itemDTO.Id));
        Assert.IsTrue(logs[1].Contains(_itemDTO.Title));
        Assert.IsTrue(logs[1].Contains(_itemDTO.Catalog.Title));
        Assert.IsTrue(logs[1].Contains("Duracion:"));
        Assert.IsTrue(logs[1].Contains("Comparaciones:"));
        Assert.IsTrue(logs[1].Contains("Posibles duplicados:"));
    }
[TestMethod]
public void TakeStockItem_ShouldDecreaseStockCorrectly()
{
    var catalog = new Catalog("Catalogo Test", "Descripcion del Catalogo");
    _catalogRepository.Add(catalog);
    
    var item = new Item("1001", "Producto Test", "Marca", "Modelo", "Descripción", "Categoría", 100, 10, null, catalog, _user);
    catalog.AddItem(item);

    var itemDto = new ItemDTO
    {
        Id = item.Id,
        Title = item.Title,
        Brand = item.Brand,
        Model = item.Model,
        Description = item.Description,
        Category = item.Category,
        Price = item.Price,
        Stock = item.Stock,
        ImageBase64 = item.ImageBase64,
        Catalog = catalog,
        Creator = _user
    };

    _itemService.TakeStockItem(itemDto, 5);

    Assert.AreEqual(5, item.Stock); 
    Assert.AreEqual(5, itemDto.Stock);
}

[TestMethod]
public void TakeStockItem_ShouldThrowExceptionWhenNotEnoughStock()
{
    var catalog = new Catalog("Catalogo Test", "Descripcion del Catalogo");
    _catalogRepository.Add(catalog);

    var item = new Item("1002", "Producto Test", "Marca", "Modelo", "Descripción", "Categoría", 100, 3, null, catalog, _user);
    catalog.AddItem(item);

    var itemDto = new ItemDTO
    {
        Id = item.Id,
        Title = item.Title,
        Brand = item.Brand,
        Model = item.Model,
        Description = item.Description,
        Category = item.Category,
        Price = item.Price,
        Stock = item.Stock,
        ImageBase64 = item.ImageBase64,
        Catalog = catalog,
        Creator = _user
    };

    Assert.ThrowsException<ArgumentException>(() => _itemService.TakeStockItem(itemDto, 5)); // Debería lanzar una excepción porque el stock es insuficiente
    }
    [TestMethod]
    public void ItemService_UpdateItem_LogsCorrectly()
    {
        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title="TituloItem",
            Brand="MarcaItem",
            Model="ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 200,
            Stock = 9,
            ImageBase64 = null,
            Catalog = _catalog,
            Creator = _user
        };
        _itemService.UpdateItem(_itemDTO,_item.Id);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2,logs.Count);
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
        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title="TituloItem",
            Brand="MarcaItem",
            Model="ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 200,
            Stock = 9,
            ImageBase64 = null,
            Catalog = _catalog,
            Creator = _user
        };
        _itemService.UpdateItem(_itemDTO,_item.Id);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2,logs.Count);
        Assert.IsTrue(logs[1].Contains("Deteccion automatica de duplicados"));
        Assert.IsTrue(logs[1].Contains(_item.Id));
        Assert.IsTrue(logs[1].Contains(_itemDTO.Title));
        Assert.IsTrue(logs[1].Contains(_itemDTO.Catalog.Title));
        Assert.IsTrue(logs[1].Contains("Duracion:"));
        Assert.IsTrue(logs[1].Contains("Comparaciones:"));
        Assert.IsTrue(logs[1].Contains("Posibles duplicados:"));
    }

    [TestMethod]
    public void GenerateUniqueId_ShouldReturnOriginalIdWhenIdIsUnique()
    {
        var catalog = new Catalog("Catalogo Test", "Descripcion del Catalogo");
        _catalogRepository.Add(catalog);
        var uniqueId = _itemService.GenerateUniqueId("101", catalog);
        Assert.AreEqual("101", uniqueId);
    }

    [TestMethod]
    public void ItemService_CreateItem_ValidImageDoesNotLogImageDetails()
    {
        string testImagePath = "../../../testImage.txt";
        File.WriteAllText(testImagePath, "image data");
        
        ItemDTO _itemDTO = new ItemDTO(){
            Id = "500",
            Title="TituloItem",
            Brand="MarcaItem",
            Model="ModeloItem",
            Description = "DescripcionItem",
            Category = "CategoriaItem",
            Price = 100,
            Stock = 3,
            ImageBase64 = testImagePath,
            Catalog = _catalog,
            Creator = _user
        };
        _itemService.CreateItem(_itemDTO);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2,logs.Count);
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