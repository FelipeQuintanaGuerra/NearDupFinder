using Domain;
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

    [TestMethod]
    public void CatalogRepository_GetAll_EmptyListCountIsZero()
    {
        CatalogRepository catalogRepository = new CatalogRepository();
        Assert.AreEqual(catalogRepository.GetAll().Count,0);
    }
}