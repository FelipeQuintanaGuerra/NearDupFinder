using Domain;
using DTOs;
using Repositories;
using Services;

namespace ServicesTests;

[TestClass]
public class CatalogServiceTests
{
    private CatalogRepository _catalogRepository;
    private ClusterRepository _clusterRepository;
    private CatalogService catalogService;
    private CatalogDTO catalogDTO;
    private Catalog _catalog;
    private Item _item1;
    private Item _item2;

    [TestInitialize]
    public void SetUp()
    {
        _catalogRepository = new CatalogRepository();
        _clusterRepository = new ClusterRepository();
        catalogService = new CatalogService(_catalogRepository, _clusterRepository);

        catalogDTO = new CatalogDTO { Title = "CatalogoTitle", Description = "Desc" };

        _catalog = new Catalog("Electrónica", "TVs y Audio");
        _item1 = new Item("1", "TV Samsung", "Samsung", "Q90", "Smart TV 55\"", "Televisores", _catalog);
        _item2 = new Item("2", "Televisor Samsung Q90", "Samsung", "Q90", "Televisor 55 pulgadas", "Televisores", _catalog);
        _catalog.AddItem(_item1);
        _catalog.AddItem(_item2);
    }

    [TestMethod]
    public void CatalogService_GetInitializedWithRepositoryCorrectly()
    {
        Assert.IsNotNull(catalogService);
    }

    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogService_NullRepositoryThrowsException()
    {
        catalogService = new CatalogService(null, new ClusterRepository());
    }

    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogService_NullClusterRepositoryThrowsException()
    {
        catalogService = new CatalogService(new CatalogRepository(), null);
    }

    [TestMethod]
    public void CatalogService_GetAllCatalogs_NoCatalogsInRepositoryReturns0()
    {
        var result = catalogService.GetAllCatalogs();
        Assert.AreEqual(0, result.Count, "El repositorio debería estar vacío al inicio del test.");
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
    public void CreateClusterFromDuplicates_ShouldCreateClusterSuccessfully()
    {
        catalogService.AddCatalog(catalogDTO);
        var catalog = _catalogRepository.GetCatalogByTitle(catalogDTO.Title);

        var item1 = new Item("1", "TV Samsung", "Samsung", "Q90", "Smart TV 55\"", "Televisores", catalog);
        var item2 = new Item("2", "Televisor Samsung Q90", "Samsung", "Q90", "Televisor 55 pulgadas", "Televisores", catalog);
        catalog.AddItem(item1);
        catalog.AddItem(item2);

        var cluster = catalogService.CreateClusterFromDuplicates(catalog.Title, new List<Item> { item1, item2 });

        Assert.IsNotNull(cluster);
        Assert.AreEqual(2, cluster.Members.Count);
        Assert.AreEqual(catalog, cluster.Catalog);
        Assert.AreEqual(cluster, _clusterRepository.GetAll().First());
        Assert.IsTrue(catalog.Clusters.Contains(cluster));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateClusterFromDuplicates_ShouldThrow_WhenCatalogTitleIsEmpty()
    {
        catalogService.CreateClusterFromDuplicates("", new List<Item>());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateClusterFromDuplicates_ShouldThrow_WhenItemListIsNullOrEmpty()
    {
        catalogService.AddCatalog(catalogDTO);
        catalogService.CreateClusterFromDuplicates(catalogDTO.Title, new List<Item>());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateClusterFromDuplicates_ShouldThrow_WhenCatalogDoesNotExist()
    {
        var catalogTitle = "Inexistente";
        var fakeItem = new Item("1", "Item", "Marca", "Modelo", "Desc", "Cat", new Catalog("Otro", "Desc"));
        catalogService.CreateClusterFromDuplicates(catalogTitle, new List<Item> { fakeItem });
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateClusterFromDuplicates_ShouldThrow_WhenItemsBelongToDifferentCatalogs()
    {
        catalogService.AddCatalog(catalogDTO);
        var catalog = _catalogRepository.GetCatalogByTitle(catalogDTO.Title);
        var otherCatalog = new Catalog("Otro", "Desc");

        var item1 = new Item("1", "TV1", "Marca", "Mod", "Desc", "Cat", catalog);
        var item2 = new Item("2", "TV2", "Marca", "Mod", "Desc", "Cat", otherCatalog);

        catalogService.CreateClusterFromDuplicates(catalog.Title, new List<Item> { item1, item2 });
    }

    [TestMethod]
    public void GetClustersByCatalogTitle_ShouldReturnClusterDisplayDTOsCorrectly()
    {
        var catalog = new Catalog("Electrónica", "TVs y Audio");
        _catalogRepository.Add(catalog);

        var item1 = new Item("1", "TV Samsung", "Samsung", "Q90", "Smart TV", "Electro", catalog);
        var item2 = new Item("2", "Televisor Samsung Q90", "Samsung", "Q90", "Televisor 55 pulgadas", "Electro", catalog);
        var cluster = new Cluster(new List<Item> { item1, item2 });

        _clusterRepository.Add(cluster);
        catalog.AddCluster(cluster);

        var result = catalogService.GetClustersByCatalogTitle(catalog.Title);

        Assert.AreEqual(1, result.Count);
        var dto = result.First();
        Assert.AreEqual("Televisor Samsung Q90", dto.CanonicalTitle);
        Assert.AreEqual("Televisor 55 pulgadas", dto.CanonicalDescription);
        Assert.AreEqual(2, dto.Members.Count);
        Assert.IsTrue(dto.Members.Any(m => m.IsCanonical));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void GetClustersByCatalogTitle_ShouldThrow_WhenCatalogDoesNotExist()
    {
        catalogService.GetClustersByCatalogTitle("Inexistente");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void GetClustersByCatalogTitle_ShouldThrow_WhenTitleIsEmpty()
    {
        catalogService.GetClustersByCatalogTitle("");
    }

    [TestMethod]
    public void GetClustersByCatalogTitle_ShouldReturnEmptyList_WhenCatalogHasNoClusters()
    {
        _catalogRepository.Add(_catalog);

        var result = catalogService.GetClustersByCatalogTitle(_catalog.Title);

        Assert.IsNotNull(result, "No debe devolver null.");
        Assert.AreEqual(0, result.Count, "Debe devolver una lista vacía si no hay clusters.");
    }

    [TestMethod]
    public void GetClustersByCatalogTitle_ShouldReturnAllClusters_WhenMultipleExist()
    {
        _catalogRepository.Add(_catalog);

        var cluster1 = new Cluster(new List<Item> { _item1, _item2 });
        var item3 = new Item("3", "TV LG", "LG", "CX", "Smart OLED", "Televisores", _catalog);
        var item4 = new Item("4", "Televisor LG CX", "LG", "CX", "Pantalla OLED 55 pulgadas", "Televisores", _catalog);
        var cluster2 = new Cluster(new List<Item> { item3, item4 });

        _clusterRepository.Add(cluster1);
        _clusterRepository.Add(cluster2);

        _catalog.AddCluster(cluster1);
        _catalog.AddCluster(cluster2);

        var result = catalogService.GetClustersByCatalogTitle(_catalog.Title);

        Assert.AreEqual(2, result.Count, "Debe devolver los dos clústeres.");
        Assert.IsTrue(result.Any(c => c.CanonicalTitle.Contains("Samsung")));
        Assert.IsTrue(result.Any(c => c.CanonicalTitle.Contains("LG")));
    }
    
    [TestMethod]
    public void CatalogService_GetCatalogItems_ReturnsCatalogItemDTOsList()
    {
        _catalogRepository.Add(_catalog);
        List<GetItemDTO> itemList = catalogService.GetCatalogItems(_catalog.Title);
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
}
