using Domain;
using Repositories;

namespace RepositoriesTests;

[TestClass]
public class CatalogRepositoryTests
{
    CatalogRepository catalogRepository;
    Catalog catalog;
    
    [TestInitialize]
    public void OnInitialize()
    {
        catalogRepository = new CatalogRepository();
        catalog = new Catalog("CatalogTitle", "CatalogDescription");
    }

    [TestMethod]
    public void CatalogRepository_GetInitializedCorrectly()
    {
        Assert.IsNotNull(catalogRepository);
    }

    [TestMethod]
    public void CatalogRepository_GetAll_EmptyListCountIsZero()
    {
        Assert.AreEqual(catalogRepository.GetAll().Count,0);
    }

    [TestMethod]
    public void CatalogRepository_AddCatalog_AddsCorrectly()
    {
        catalogRepository.Add(catalog);
        Assert.IsTrue(catalogRepository.GetAll().Contains(catalog));
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogRepository_Add_NullCatalogThrowsException()
    {
        catalogRepository.Add(null);
    }
    
    [TestMethod]
    public void CatalogRepository_GetCatalogByTitle_ReturnsCatalogCorrectly()
    {
        catalogRepository.Add(catalog);
        Assert.AreEqual(catalogRepository.GetCatalogByTitle("CatalogTitle"),catalog);
    }
    
    [TestMethod]
    public void CatalogRepository_DeleteCatalogByTitle_DeletsCatalogCorrectly()
    {
        catalogRepository.Add(catalog);
        catalogRepository.DeleteCatalogByTitle("CatalogTitle");
        Assert.IsFalse(catalogRepository.GetAll().Contains(catalog));
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void CatalogRepository_Add_SameCatalogTwice_ThrowsException()
    {
        catalogRepository.Add(catalog);
        catalogRepository.Add(catalog);
    }
}