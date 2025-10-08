using Domain;
using DTOs;
using Repositories;
using Services;

namespace ServicesTests;

[TestClass]
public class CatalogServiceTests
{
    CatalogRepository catalogRepository;
    CatalogService catalogService;
    Catalog catalog;
    
    [TestInitialize]
    public void OnInitialize()
    {
        catalogRepository = new CatalogRepository();
        catalogService = new CatalogService(catalogRepository);
        catalog = new Catalog("CatalogTitle","CatalogDescription");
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
        catalogService = new CatalogService(null);
    }
    
    [TestMethod]
    public void CatalogService_GetAllCatalogs_NoCatalogsInRepositoryReturns0()
    {
        Assert.AreEqual(catalogService.GetAllCatalogs().Count,0);
    }
    
    [TestMethod]
    public void CatalogService_AddCatalog_StoresCatalogCorrectly()
    {
        catalogService.AddCatalog(catalog);
        Assert.IsTrue(catalogService.GetAllCatalogs().Contains(catalog));
    }
    
    [TestMethod]
    public void CatalogService_DeleteCatalog_DeletesCatalogCorrectly()
    {
        catalogService.AddCatalog(catalog);
        catalogService.DeleteCatalog(catalog.Title);
        Assert.IsFalse(catalogService.GetAllCatalogs().Contains(catalog));
    }
    
    [TestMethod]
    public void CatalogService_ToEntityFromCatalogDTO_ReturnsCatalogCorrectly()
    {
        CatalogDTO catalogDTO = new CatalogDTO(){ Title="CatalogDTOTitle", Description="CatalogDTODescription"};
        Catalog entityCatalog = catalogService.ToEntityFromCatalogDTO(catalogDTO);
        Assert.AreEqual(catalogDTO.Title, entityCatalog.Title);
        Assert.AreEqual(catalogDTO.Description, entityCatalog.Description);
    }
    
    [TestMethod]
    public void CatalogService_AddCatalog_StoresCatalogCorrectlyFromDTO()
    {
        CatalogDTO catalogDTO = new CatalogDTO(){ Title="CatalogDTOTitle", Description="CatalogDTODescription"};
        catalogService.AddCatalog(catalogDTO);
        Assert.AreEqual(catalogService.GetAllCatalogs().First().Title, catalogDTO.Title);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogService_ToEntityFromCatalogDTO_NullCatalogDTOThrowsException()
    {
        Catalog entityCatalog = catalogService.ToEntityFromCatalogDTO(null);
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void CatalogService_ToEntityFromCatalogDTO_DefaultDTOThrowsException()
    {
        CatalogDTO catalogDTO = new CatalogDTO(){};
        catalogService.ToEntityFromCatalogDTO(catalogDTO);
    }
}