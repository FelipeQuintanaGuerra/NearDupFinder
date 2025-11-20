using Domain;
using DTOs;
using Logging;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Services;

namespace ServicesTests;

[TestClass]
public class CatalogServiceTests
{
    private SqlContext _context;
    private CatalogRepository _catalogRepository;
    private CatalogService catalogService;
    private CatalogDTO catalogDTO;
    private Catalog _catalog;
    private Item _item1;
    private Item _item2;
    private AuditLogger _auditLogger;
    private SessionRepository _sessionRepository;
    private ClusterRepository _clusterRepository;
    private NotificationRepository _notificationRepository;
    private GetUserDTO _userDto;
    private UserProvider _userProvider;
    private User _user;
    
    [TestInitialize]
    public void SetUp()
    {
        _userDto = new GetUserDTO()
        {
            Name="UserName",
            IsReviewer = true,
            IsAdmin = true,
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
        _notificationRepository = new NotificationRepository(_context);
        catalogService = new CatalogService(_catalogRepository,_auditLogger, _clusterRepository, _notificationRepository);

        catalogDTO = new CatalogDTO { Title = "CatalogoTitle", Description = "Desc" };
        _user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000,1,1), "Password123@", 0);
        _catalog = new Catalog("Electrónica", "TVs y Audio");
        _item1 = new Item("1", "TV Samsung", "Samsung", "Q90", "Smart TV 55\"", "Televisores",100,5,null, _catalog, _user);
        _item2 = new Item("2", "Televisor Samsung Q90", "Samsung", "Q90", "Televisor 55 pulgadas", "Televisores",100,5,null, _catalog, _user);
        _catalog.AddItem(_item1);
        _catalog.AddItem(_item2);

    }

    [TestMethod]
    public void CatalogService_GetInitializedWithRepositoryAndAuditLoggerCorrectly()
    {
        Assert.IsNotNull(catalogService);
    }

    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogService_NullRepositoryThrowsException()
    {
        catalogService = new CatalogService(null,_auditLogger, _clusterRepository, _notificationRepository);
    }

    [TestMethod]
    public void CatalogService_GetAllCatalogs_NoCatalogsInRepositoryReturns0()
    {
        _catalogRepository.Clear();
        var result = catalogService.GetAllCatalogs();
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void CatalogService_DeleteCatalog_DeletesCatalogCorrectly()
    {
        catalogService.AddCatalog(catalogDTO);
        catalogService.DeleteCatalog(catalogDTO.Title);

        var remaining = catalogService.GetAllCatalogs();
        Assert.IsFalse(remaining.Any(c => c.Title == catalogDTO.Title),
            "El catálogo no se eliminó correctamente.");
    }

    [TestMethod]
    public void CatalogService_ToEntityFromCatalogDTO_ReturnsCatalogCorrectly()
    {
        Catalog entityCatalog = catalogService.ToEntityFromCatalogDTO(catalogDTO);

        Assert.AreEqual(catalogDTO.Title, entityCatalog.Title);
        Assert.AreEqual(catalogDTO.Description, entityCatalog.Description);
    }

    [TestMethod]
    public void CatalogService_AddCatalog_StoresCatalogCorrectlyFromDTO()
    {
        catalogService.AddCatalog(catalogDTO);

        var allCatalogs = catalogService.GetAllCatalogs();
        Assert.AreEqual(1, allCatalogs.Count, "Debería haber un solo catálogo agregado.");
        Assert.AreEqual(catalogDTO.Title, allCatalogs.First().Title);
    }

    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogService_ToEntityFromCatalogDTO_NullCatalogDTOThrowsException()
    {
        _ = catalogService.ToEntityFromCatalogDTO(null);
    }

    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void CatalogService_ToEntityFromCatalogDTO_DefaultDTOThrowsException()
    {
        var defaultCatalogDTO = new CatalogDTO();
        catalogService.ToEntityFromCatalogDTO(defaultCatalogDTO);
    }

    [TestMethod]
    public void CatalogService_GetAllCatalogs_ReturnsCatalogDTOList()
    {
        var result = catalogService.GetAllCatalogs();
        Assert.IsInstanceOfType(result, typeof(List<CatalogDTO>));
    }

    [TestMethod]
    public void CatalogService_GetCatalogByTitle_ReturnsCatalogDTOCorrectly()
    {
        catalogService.AddCatalog(catalogDTO);

        CatalogDTO result = catalogService.GetCatalogByTitle(catalogDTO.Title);

        Assert.AreEqual(catalogDTO.Title, result.Title);
        Assert.AreEqual(catalogDTO.Description, result.Description);
        CollectionAssert.AreEqual(catalogDTO.Items, result.Items);
    }

    [TestMethod]
    public void CatalogService_UpdateCatalog_UpdateCatalogCorrectly()
    {
        catalogService.AddCatalog(catalogDTO);

        var updateDTO = new CatalogDTO
        {
            Title = "UpdateCatalogTitle",
            Description = "UpdateCatalogDescription"
        };

        catalogService.UpdateCatalog(catalogDTO.Title, updateDTO);

        var updated = catalogService.GetCatalogByTitle(updateDTO.Title);
        Assert.IsNull(catalogService.GetCatalogByTitle(catalogDTO.Title));
        Assert.AreEqual(updateDTO.Title, updated.Title);
        Assert.AreEqual(updateDTO.Description, updated.Description);
    }

    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void CatalogService_UpdateCatalog_TitleNotFoundThrowsException()
    {
        catalogService.UpdateCatalog(catalogDTO.Title, catalogDTO);
    }

    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogService_UpdateCatalog_NullCatalogDTOThrowsException()
    {
        catalogService.AddCatalog(catalogDTO);
        catalogService.UpdateCatalog(catalogDTO.Title, null);
    }
    
    [TestMethod]
    public void CatalogService_GetCatalogItems_ReturnsCatalogItemDTOsList()
    {
        _catalogRepository.Add(_catalog);
        List<ItemDTO> itemList = catalogService.GetCatalogItems(_catalog.Title);
        Assert.AreEqual(_catalog.Items.Count,itemList.Count);
        Assert.AreEqual(_catalog.Items.First().Title, itemList[0].Title);
        Assert.AreEqual(_catalog.Items.First().Id, itemList[0].Id);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CatalogService_GetCatalogItems_NonExistingCatalogThrowsException()
    {
        catalogService.GetCatalogItems("NonExisting");
    }
    
    [TestMethod]
    public void Clear_ShouldRemoveAllCatalogsFromRepository()
    {
        var catalog1 = new Catalog("Tech", "Technology related products");
        var catalog2 = new Catalog("Books", "All kinds of books");

        _catalogRepository.Add(catalog1);
        _catalogRepository.Add(catalog2);

        _catalogRepository.Clear();

        var allCatalogs = _catalogRepository.GetAll();
        Assert.AreEqual(0, allCatalogs.Count, "El repositorio debería quedar vacío después de llamar a Clear().");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CatalogService_GetCatalogDuplicates_CatalogNotFoundThrowsException()
    {
        catalogService.GetCatalogDuplicates("Inexistente");
    }

    [TestMethod]
    public void CatalogService_GetCatalogDuplicates_ReturnsDuplicatesCorrectly()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var duplicate1 = new Duplicate(_item1, _item2);
        var duplicate2 = new Duplicate(_item1, _item2);
        catalog.Duplicates.Add(duplicate1);
        catalog.Duplicates.Add(duplicate2);
        _catalogRepository.Add(catalog);

        var result = catalogService.GetCatalogDuplicates(catalog.Title);

        Assert.AreEqual(2, result.Count);
        Assert.AreSame(duplicate1, result[0]);
        Assert.AreSame(duplicate2, result[1]);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CatalogService_GetCatalogClusters_CatalogNotFoundThrowsException()
    {
        catalogService.GetCatalogClusters("Inexistente");
    }

    [TestMethod]
    public void CatalogService_GetCatalogClusters_ReturnsClustersCorrectly()
    {
        var cluster1 = new Cluster(new List<Item>(){_item2, _item2});
        var cluster2 = new Cluster(new List<Item>(){_item1, _item1});
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        catalog._clusters.Add(cluster1);
        catalog._clusters.Add(cluster2);
        _catalogRepository.Add(catalog);

        var result = catalogService.GetCatalogClusters(catalog.Title);

        Assert.AreEqual(2, result.Count);
        Assert.AreSame(cluster1, result[0]);
        Assert.AreSame(cluster2, result[1]);
    }

    [TestMethod]
    public void CatalogService_CheckClusters_AddsItemToExistingCluster()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var item1 = new Item("1", "TV", "Samsung", "QLED", "Smart TV", "Televisores",100,5, null,catalog, _user);
        var item2 = new Item("2", "Heladera", "LG", "TwinCool", "Con freezer", "Electrodomésticos",100,5,null, catalog, _user);
        var cluster = new Cluster(new List<Item> { item1 });
        catalog._clusters.Add(cluster);
        _catalogRepository.Add(catalog);

        catalogService.CheckClusters(item1, item2, catalog);

        Assert.IsTrue(cluster.Members.Contains(item2));
        Assert.AreEqual(1, catalog._clusters.Count);
    }

    [TestMethod]
    public void CatalogService_CheckClusters_AddsItemToExistingClusterInverted()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var item1 = new Item("1", "TV", "Samsung", "QLED", "Smart TV", "Televisores",100,5, null,catalog, _user);
        var item2 = new Item("2", "Heladera", "LG", "TwinCool", "Con freezer", "Electrodomésticos",100,5,null, catalog, _user);
        var cluster = new Cluster(new List<Item> { item1 });
        catalog._clusters.Add(cluster);
        _catalogRepository.Add(catalog);

        catalogService.CheckClusters(item2, item1, catalog);

        Assert.IsTrue(cluster.Members.Contains(item2));
        Assert.AreEqual(1, catalog._clusters.Count);
    }

    [TestMethod]
    public void CatalogService_CheckClusters_BothItemsInCluster()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var item1 = new Item("1", "TV", "Samsung", "QLED", "Smart TV", "Televisores",100,5,null, catalog, _user);
        var item2 = new Item("2", "Heladera", "LG", "TwinCool", "Con freezer", "Electrodomésticos",100,5, null,catalog, _user);
        var cluster = new Cluster(new List<Item> { item1, item2 });
        catalog._clusters.Add(cluster);
        _catalogRepository.Add(catalog);

        catalogService.CheckClusters(item2, item1, catalog);

        Assert.AreEqual(1, catalog._clusters.Count);
    }

    [TestMethod]
    public void CatalogService_CheckClusters_CreatesNewClusterIfNoMatchFound()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var item1 = new Item("1", "TV", "Samsung", "QLED", "Smart TV", "Televisores",100,5,null, catalog, _user);
        var item2 = new Item("2", "Heladera", "LG", "TwinCool", "Con freezer", "Electrodomésticos",100,5, null,catalog, _user);
        _catalogRepository.Add(catalog);

        catalogService.CheckClusters(item1, item2, catalog);

        Assert.AreEqual(1, catalog._clusters.Count);
        Assert.IsTrue(catalog._clusters[0].Members.Contains(item1));
        Assert.IsTrue(catalog._clusters[0].Members.Contains(item2));
    }
    [TestMethod]
    public void ToEntityFromCatalogDTO_WithItems_AddsAllItemsToCatalog()
    {
        var catalog = new Catalog("Test Catalog", "Test Description");

        var item1 = new Item("1", "TV", "Samsung", "QLED", "Smart TV", "Televisores",100,5,null, catalog, _user);
        var item2 = new Item("2", "Heladera", "LG", "TwinCool", "Con freezer", "Electrodomésticos",100,5, null,catalog, _user);

        var dto = new CatalogDTO
        {
            Title = "Test Catalog",
            Description = "Test Description",
            Items = new List<Item> { item1, item2 }
        };

        var resultCatalog = catalogService.ToEntityFromCatalogDTO(dto);

        Assert.AreEqual(dto.Title, resultCatalog.Title);
        Assert.AreEqual(dto.Description, resultCatalog.Description);
        Assert.AreEqual(2, resultCatalog.Items.Count);
        CollectionAssert.AreEquivalent(dto.Items.ToList(), resultCatalog.Items.ToList());
    }

    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogService_NullAuditLoggerThrowsException()
    {
        catalogService = new CatalogService(_catalogRepository,null, _clusterRepository, _notificationRepository);
    }
    
    [TestMethod]
    public void CatalogService_AddCatalog_LogsCorrectly()
    {
        catalogService.AddCatalog(catalogDTO);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(1,logs.Count);
        Assert.IsTrue(logs[0].Contains("Alta de catalogo"));
    }
    
    [TestMethod]
    public void CatalogService_AddCatalog_LogsInCorrectFormat()
    {
        catalogService.AddCatalog(catalogDTO);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(1,logs.Count);
        Assert.IsTrue(logs[0].Contains(catalogDTO.Title));
        Assert.IsTrue(logs[0].Contains(catalogDTO.Description));
    }
    
    [TestMethod]
    public void CatalogService_DeleteCatalog_LogsCorrectly()
    {
        catalogService.AddCatalog(catalogDTO);
        catalogService.DeleteCatalog(catalogDTO.Title);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2,logs.Count);
        Assert.IsTrue(logs[1].Contains("Eliminacion de catalogo"));
        Assert.IsTrue(logs[1].Contains(catalogDTO.Title));
    }
    
    [TestMethod]
    public void CatalogService_UpdateCatalog_LogsCorrectly()
    {
        catalogService.AddCatalog(catalogDTO);
        CatalogDTO updateCatalog = new CatalogDTO()
        {
            Title = "New Catalog Name",
            Description = "New Description",
        };
        catalogService.UpdateCatalog(catalogDTO.Title, updateCatalog);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2,logs.Count);
        Assert.IsTrue(logs[1].Contains("Actualizacion de catalogo"));
        Assert.IsTrue(logs[1].Contains(catalogDTO.Title));
        Assert.IsTrue(logs[1].Contains(updateCatalog.Title));
        Assert.IsTrue(logs[1].Contains(catalogDTO.Description));
        Assert.IsTrue(logs[1].Contains(updateCatalog.Description));
    }
    
    [TestMethod]
    public void CatalogService_CheckClusters_CreatesNewClusterIfNoMatchFoundAndLogsCorrectly()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var item1 = new Item("1", "TV", "Samsung", "QLED", "Smart TV", "Televisores",100,5, null,catalog, _user);
        var item2 = new Item("2", "Heladera", "LG", "TwinCool", "Con freezer", "Electrodomésticos",100,5,null, catalog, _user);
        _catalogRepository.Add(catalog);

        catalogService.CheckClusters(item1, item2, catalog);
    
        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2,logs.Count);
        Assert.IsTrue(logs[1].Contains("Creacion de cluster de duplicados"));
        Assert.IsTrue(logs[1].Contains(catalog.Title));
        Assert.IsTrue(logs[1].Contains(item1.Id));
        Assert.IsTrue(logs[1].Contains(item1.Title));
        Assert.IsTrue(logs[1].Contains(item2.Id));
        Assert.IsTrue(logs[1].Contains(item2.Title));
        Assert.IsTrue(logs[1].Contains("Item canonico de cluster: "));
    }
    
    [TestMethod]
    public void CatalogService_CheckClusters_AddsItemToExistingClusterAndLogsCorrectly()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var item1 = new Item("1", "TV", "Samsung", "QLED", "Smart TV", "Televisores",100,5, null,catalog, _user);
        var item2 = new Item("2", "Heladera", "LG", "TwinCool", "Con freezer", "Electrodomésticos",100,5, null,catalog, _user);
        var cluster = new Cluster(new List<Item> { item1 });
        catalog._clusters.Add(cluster);
        _catalogRepository.Add(catalog);

        catalogService.CheckClusters(item1, item2, catalog);
    
        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2,logs.Count);
        Assert.IsTrue(logs[1].Contains("Union de cluster"));
        Assert.IsTrue(logs[1].Contains(catalog.Title));
        Assert.IsTrue(logs[1].Contains(item1.Id));
        Assert.IsTrue(logs[1].Contains(item1.Title));
        Assert.IsTrue(logs[1].Contains(item2.Id));
        Assert.IsTrue(logs[1].Contains(item2.Title));
        Assert.IsTrue(logs[1].Contains("Item canonico de cluster: "));
    }
    
    [TestMethod]
    public void CatalogService_CheckClusters_AddsItemToExistingClusterInvertedAndLogsCorrectly()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var item1 = new Item("1", "TV", "Samsung", "QLED", "Smart TV", "Televisores",100,5, null,catalog, _user);
        var item2 = new Item("2", "Heladera", "LG", "TwinCool", "Con freezer", "Electrodomésticos",100,5, null,catalog, _user);
        var cluster = new Cluster(new List<Item> { item1 });
        catalog._clusters.Add(cluster);
        _catalogRepository.Add(catalog);

        catalogService.CheckClusters(item2, item1, catalog);
    
        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(2,logs.Count);
        Assert.IsTrue(logs[1].Contains("Union de cluster"));
        Assert.IsTrue(logs[1].Contains(catalog.Title));
        Assert.IsTrue(logs[1].Contains(item1.Id));
        Assert.IsTrue(logs[1].Contains(item1.Title));
        Assert.IsTrue(logs[1].Contains(item2.Id));
        Assert.IsTrue(logs[1].Contains(item2.Title));
        Assert.IsTrue(logs[1].Contains("Item canonico de cluster: "));
    }
    
    [TestMethod]
    public void CatalogService_CheckClusters_BothItemsInClusterJustLogsDuplicateConfirmation()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var item1 = new Item("1", "TV", "Samsung", "QLED", "Smart TV", "Televisores",100,5,null, catalog, _user);
        var item2 = new Item("2", "Heladera", "LG", "TwinCool", "Con freezer", "Electrodomésticos",100,5,null, catalog, _user);
        var cluster = new Cluster(new List<Item> { item1, item2 });
        catalog._clusters.Add(cluster);
        _catalogRepository.Add(catalog);

        catalogService.CheckClusters(item2, item1, catalog);
    
        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(1,logs.Count);
        Assert.IsTrue(logs[0].Contains("Confirmacion de duplicado"));
        Assert.IsTrue(logs[0].Contains(catalog.Title));
        Assert.IsTrue(logs[0].Contains(item1.Id));
        Assert.IsTrue(logs[0].Contains(item1.Title));
        Assert.IsTrue(logs[0].Contains(item2.Id));
        Assert.IsTrue(logs[0].Contains(item2.Title));
    }
    
    [TestMethod]
    public void CatalogService_GetCanonicalAndUnclusteredItems_ReturnsCorrectItemDTOsList()
    {
        Item _item3 = new Item("3", "Iphone 5", "Apple", "5", "Iphone5", "Celulares",399,10,null, _catalog, _user);
        Item _item4 = new Item("4", "Iphone5", "Apple", "5", "Iphone 5", "Celulares",400,5,null, _catalog, _user);
        _catalog.AddItem(_item3);
        _catalog.AddItem(_item4);
        int totalStock = _item3.Stock + _item4.Stock;
        Cluster cluster1 = new Cluster(new List<Item>(){_item3, _item4});
        _catalog.AddCluster(cluster1);
        _catalogRepository.Add(_catalog);
        List<ItemDTO> itemList = catalogService.GetCanonicalAndUnclusteredItems(_catalog.Title);
        Assert.AreEqual(3,itemList.Count);
        Assert.IsTrue(itemList.Any(i => i.Id == _item1.Id));
        Assert.IsTrue(itemList.Any(i => i.Id == _item2.Id));
        Assert.IsFalse(itemList.Any(i => i.Id == _item3.Id));
        Assert.IsTrue(itemList.Any(i => i.Id == _item4.Id));
        Assert.IsTrue(itemList.Any(i => i.Stock == totalStock));
    }

    [TestMethod]
    public void CatalogService_GetCanonicalAndUnclusteredItems_EmptyCatalogReturnsEmptyList()
    {
        Catalog emptyCatalog = new Catalog("Vacio", "Nada");
        _catalogRepository.Add(emptyCatalog);
        List<ItemDTO> itemList = catalogService.GetCanonicalAndUnclusteredItems(emptyCatalog.Title);
        Assert.AreEqual(0,itemList.Count);
    }
    [TestMethod]
    public void CheckClustersAndReturnClusterMembers_BothItemsAlreadyInSameCluster()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var i1 = new Item("1","A","brand","model","desc","cat",100,3,"imgA",catalog, _user);
        var i2 = new Item("2","B","brand","model","desc","cat",200,5,"imgB",catalog, _user);
        catalog.AddItem(i1);
        catalog.AddItem(i2);

        var existing = new Cluster(new List<Item>{ i1, i2 });
        catalog._clusters.Add(existing);
        _catalogRepository.Add(catalog);

        var members = catalogService.CheckClustersAndReturnClusterMembers(
            catalog.Title, i1.Id, i2.Id
        );

        Assert.AreEqual(2, members.Count);
        Assert.IsTrue(members.Any(x => x.Id == i1.Id));
        Assert.IsTrue(members.Any(x => x.Id == i2.Id));
    }
    
    [TestMethod]
    public void CheckClustersAndReturnClusterMembers_OneInsideClusterOtherOutside()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var i1 = new Item("1","A","brand","model","desc","cat",100,3,"imgA",catalog, _user);
        var i2 = new Item("2","B","brand","model","desc","cat",200,5,"imgB",catalog, _user);
        catalog.AddItem(i1);
        catalog.AddItem(i2);

        var cluster = new Cluster(new List<Item>{ i1 });
        catalog._clusters.Add(cluster);
        _catalogRepository.Add(catalog);

        var members = catalogService.CheckClustersAndReturnClusterMembers(
            catalog.Title, i1.Id, i2.Id
        );

        Assert.AreEqual(2, members.Count);
        Assert.IsTrue(members.Any(x => x.Id == i1.Id));
        Assert.IsTrue(members.Any(x => x.Id == i2.Id));
        Assert.AreEqual(1, catalog._clusters.Count);
    }
    
    [TestMethod]
    public void CheckClustersAndReturnClusterMembers_NoneInCluster()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var i1 = new Item("1","A","brand","model","desc","cat",100,3,"imgA",catalog, _user);
        var i2 = new Item("2","B","brand","model","desc","cat",200,5,"imgB",catalog, _user);
        catalog.AddItem(i1);
        catalog.AddItem(i2);
        _catalogRepository.Add(catalog);

        var members = catalogService.CheckClustersAndReturnClusterMembers(
            catalog.Title, i1.Id, i2.Id
        );

        Assert.AreEqual(1, catalog._clusters.Count);
        Assert.AreEqual(2, members.Count);
        Assert.IsTrue(members.Any(x => x.Id == i1.Id));
        Assert.IsTrue(members.Any(x => x.Id == i2.Id));
    }
    [TestMethod]
    public void ConfigureCanonicalForCluster_SetsImagePriceAndThresholdCorrectly()
    {
        
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var item1 = new Item("1", "TV", "Samsung", "QLED", "Smart TV", "Televisores", 100, 3, "imgA", catalog, _user);
        var item2 = new Item("2", "Monitor", "LG", "UltraGear", "Gaming", "Monitores", 200, 5, "imgB", catalog, _user);
        var cluster = new Cluster(new List<Item> { item1, item2 });
        catalog._clusters.Add(cluster);
        _catalogRepository.Add(catalog);

        catalogService.ConfigureCanonicalForCluster(
            catalogTitle: catalog.Title,
            selectedItemIdOrNull: item2.Id,
            price: 199.90m,
            minStockThreshold: 2, 
            creator: _user);

        Assert.AreEqual("imgB", cluster.CanonicalImageBase64);
        Assert.AreEqual(199.90m, cluster.CanonicalPrice);
        Assert.AreEqual(2, cluster.MinStockThreshold);
    }
    [TestMethod]
    public void ConfigureCanonicalForCluster_LogsConfigurationCorrectly()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        var item1 = new Item("1", "TV", "Samsung", "QLED", "Smart TV", "Televisores", 100, 3, "imgA", catalog, _user);
        var cluster = new Cluster(new List<Item> { item1 });
        catalog._clusters.Add(cluster);
        _catalogRepository.Add(catalog);

        catalogService.ConfigureCanonicalForCluster(
            catalogTitle: catalog.Title,
            selectedItemIdOrNull: item1.Id,
            price: 150.0m,
            minStockThreshold: 1, 
            creator: _user);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(1, logs.Count);
        Assert.IsTrue(logs[0].Contains("Configuración de canónico"));
        Assert.IsTrue(logs[0].Contains(catalog.Title));
        Assert.IsTrue(logs[0].Contains("150.0"));
        Assert.IsTrue(logs[0].Contains("1"));
    }
    [TestMethod]
    public void CatalogService_GetCanonicalItems_ReturnsCanonicalDTOsWithTotalStock()
    {
        Item itemA = new Item("A", "Prod A", "Brand", "M1", "Desc", "Cat", 100, 3, null, _catalog, _user);
        Item itemB = new Item("B", "Prod B", "Brand", "M2", "Desc", "Cat", 100, 7, null, _catalog, _user);
        Item itemUnclustered = new Item("99", "Random", "Brand", "X", "Desc", "Celulares", 100, 3, null, _catalog, _user);
        _catalog.AddItem(itemA);
        _catalog.AddItem(itemB);
        Cluster cluster = new Cluster(new List<Item>() { itemA, itemB });
        _catalog.AddCluster(cluster);
        _catalogRepository.Add(_catalog);
        _catalog.AddItem(itemUnclustered);
        int totalStock = itemA.Stock + itemB.Stock;
        List<ItemDTO> result = catalogService.GetCanonicalItems(_catalog.Title);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(cluster.CanonicalItem.Id, result[0].Id);
        Assert.AreEqual(totalStock, result[0].Stock);
    }
    [TestMethod]
    public void GetClusterByCanonicalItemId_ShouldThrow_WhenCatalogDoesNotExist()
    {
        Item itemA = new Item("A", "Prod A", "Brand", "M1", "Desc", "Cat", 100, 3, null, _catalog, _user);
        Item itemB = new Item("B", "Prod B", "Brand", "M2", "Desc", "Cat", 100, 7, null, _catalog, _user);
        _catalog.AddItem(itemA);
        _catalog.AddItem(itemB);
        Cluster cluster = new Cluster(new List<Item>() { itemA, itemB });
        _catalog.AddCluster(cluster);

        Assert.ThrowsException<ArgumentException>(() =>
            catalogService.GetClusterByCanonicalItemId("Inexistente", "A"));
    }

    [TestMethod]
    public void GetClusterByCanonicalItemId_ShouldReturnCluster_WhenCanonicalItemMatches()
    {
        Catalog catalog = new Catalog("Electrónica", "TVs y Audio");
        _catalogRepository.Add(catalog);
        Item itemA = new Item("A", "Prod A", "Brand", "M1", "Desc", "Cat", 100, 3, null, catalog, _user);
        Item itemB = new Item("B", "Prod B", "Brand", "M2", "Desc", "Cat", 100, 7, null, catalog, _user);
        Item itemUnclustered = new Item("99", "Random", "Brand", "X", "Desc", "Celulares", 100, 3, null, catalog, _user);
        catalog.AddItem(itemA);
        catalog.AddItem(itemB);
        Cluster cluster = new Cluster(new List<Item>() { itemA, itemB });
        catalog.AddCluster(cluster);


        var result = catalogService.GetClusterByCanonicalItemId(catalog.Title, "A");

        Assert.IsNotNull(result);
        Assert.AreEqual(cluster.CanonicalItem, result.CanonicalItem);
    }

    [TestMethod]
    public void GetClusterByCanonicalItemId_ShouldReturnNull_WhenNoClusterMatches()
    {
        Catalog catalog = new Catalog("Electrónica", "TVs y Audio");
        _catalogRepository.Add(catalog);
        Item itemA = new Item("A", "Prod A", "Brand", "M1", "Desc", "Cat", 100, 3, null, catalog, _user);
        Item itemB = new Item("B", "Prod B", "Brand", "M2", "Desc", "Cat", 100, 7, null, catalog, _user);
        Item itemUnclustered = new Item("99", "Random", "Brand", "X", "Desc", "Celulares", 100, 3, null, catalog, _user);
        catalog.AddItem(itemA);
        catalog.AddItem(itemB);
        Cluster cluster = new Cluster(new List<Item>() { itemA, itemB });
        _catalog.AddCluster(cluster);

        var result = catalogService.GetClusterByCanonicalItemId("Electrónica", "notFoundItem");

        Assert.IsNull(result);
    }
}

