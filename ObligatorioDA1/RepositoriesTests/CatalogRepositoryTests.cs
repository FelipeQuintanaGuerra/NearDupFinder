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

    [TestMethod]
    public void CatalogRepository_AddCatalog_AddsCorrectly()
    {
        CatalogRepository catalogRepository = new CatalogRepository();
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        catalogRepository.Add(catalog);
        Assert.IsTrue(catalogRepository.GetAll().Contains(catalog));
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogRepository_Add_NullCatalogThrowsException()
    {
        CatalogRepository catalogRepository = new CatalogRepository();
        catalogRepository.Add(null);
    }
    
    [TestMethod]
    public void CatalogRepository_GetCatalogByTitle_ReturnsCatalogCorrectly()
    {
        CatalogRepository catalogRepository = new CatalogRepository();
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        catalogRepository.Add(catalog);
        Assert.AreEqual(catalogRepository.GetCatalogByTitle("CatalogTitle"),catalog);
    }
    
    [TestMethod]
    public void CatalogRepository_DeleteCatalogByTitle_DeletsCatalogCorrectly()
    {
        CatalogRepository catalogRepository = new CatalogRepository();
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        catalogRepository.Add(catalog);
        catalogRepository.DeleteCatalogByTitle("CatalogTitle");
        Assert.IsFalse(catalogRepository.GetAll().Contains(catalog));
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void CatalogRepository_Add_SameCatalogTwice_ThrowsException()
    {
        CatalogRepository catalogRepository = new CatalogRepository();
        Catalog catalog = new Catalog("CatalogTitle", "CatalogDescription");
        catalogRepository.Add(catalog);
        catalogRepository.Add(catalog);
    }
}