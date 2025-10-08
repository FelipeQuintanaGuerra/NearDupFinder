using Domain;
using Repositories;
using Services;

namespace ServicesTests;

[TestClass]
public class CatalogServiceTests
{
    [TestMethod]
    public void CatalogService_GetInitializedWithRepositoryCorrectly()
    {
        CatalogRepository catalogRepository = new CatalogRepository();
        CatalogService catalogService = new CatalogService(catalogRepository);
        Assert.IsNotNull(catalogService);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogService_NullRepositoryThrowsException()
    {
        CatalogService catalogService = new CatalogService(null);
    }
    
    [TestMethod]
    public void CatalogService_GetAllCatalogs_NoCatalogsInRepositoryReturns0()
    {
        CatalogRepository catalogRepository = new CatalogRepository();
        CatalogService catalogService = new CatalogService(catalogRepository);
        Assert.AreEqual(catalogService.GetAllCatalogs().Count,0);
    }
    
    [TestMethod]
    public void CatalogService_AddCatalog_StoresCatalogCorrectly()
    {
        CatalogRepository catalogRepository = new CatalogRepository();
        CatalogService catalogService = new CatalogService(catalogRepository);
        Catalog catalog = new Catalog("CatalogTitle","CatalogDescription");
        catalogService.AddCatalog(catalog);
        Assert.IsTrue(catalogService.GetAllCatalogs().Contains(catalog));
    }
    
    [TestMethod]
    public void CatalogService_DeleteCatalog_DeletesCatalogCorrectly()
    {
        CatalogRepository catalogRepository = new CatalogRepository();
        CatalogService catalogService = new CatalogService(catalogRepository);
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        catalogService.AddCatalog(catalog);
        catalogService.DeleteCatalog(catalog.Title);
        Assert.IsFalse(catalogService.GetAllCatalogs().Contains(catalog));
    }
}