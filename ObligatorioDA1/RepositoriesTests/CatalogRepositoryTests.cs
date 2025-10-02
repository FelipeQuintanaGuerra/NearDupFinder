using Repositories;

namespace RepositoriesTests;

[TestClass]
public class CatalogRepositoryTests
{
    [TestMethod]
    public void CatalogRepository_GetInitializedCorrectly()
    {
        CatalogRepository catalogRepository = new CatalogRepository();
        Assert.IsNotNull(catalogRepository);
    }
}