using Repositories;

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
}