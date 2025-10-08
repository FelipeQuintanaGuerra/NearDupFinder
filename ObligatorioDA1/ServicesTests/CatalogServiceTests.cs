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
}