using Domain;
using Repositories;

namespace RepositoriesTests;

[TestClass]
public class CatalogRepositoryTests
{
    CatalogRepository _catalogRepository;
    Catalog catalog;
    
    [TestInitialize]
    public void OnInitialize()
    {
        _catalogRepository = new CatalogRepository();
        catalog = new Catalog("CatalogTitle", "CatalogDescription");
    }

    [TestMethod]
    public void CatalogRepository_GetInitializedCorrectly()
    {
        Assert.IsNotNull(_catalogRepository);
    }

    [TestMethod]
    public void CatalogRepository_GetAll_EmptyListCountIsZero()
    {
        Assert.AreEqual(_catalogRepository.GetAll().Count,0);
    }

    [TestMethod]
    public void CatalogRepository_Add_AddsCorrectly()
    {
        _catalogRepository.Add(catalog);
        Assert.IsTrue(_catalogRepository.GetAll().Contains(catalog));
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogRepository_Add_NullCatalogThrowsException()
    {
        _catalogRepository.Add(null);
    }
    
    [TestMethod]
    public void CatalogRepository_GetCatalogByTitle_ReturnsCatalogCorrectly()
    {
        _catalogRepository.Add(catalog);
        Assert.AreEqual(_catalogRepository.GetCatalogByTitle("CatalogTitle"),catalog);
    }
    
    [TestMethod]
    public void CatalogRepository_DeleteCatalogByTitle_DeletsCatalogCorrectly()
    {
        _catalogRepository.Add(catalog);
        _catalogRepository.DeleteCatalogByTitle("CatalogTitle");
        Assert.IsFalse(_catalogRepository.GetAll().Contains(catalog));
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void CatalogRepository_Add_SameCatalogTwice_ThrowsException()
    {
        _catalogRepository.Add(catalog);
        _catalogRepository.Add(catalog);
    }
    [TestMethod]
    public void ExistsByTitle_ShouldReturnTrue_WhenCatalogExists()
    {
        var catalog = new Catalog("Tech", "Catálogo de tecnología");
        _catalogRepository.Add(catalog);
        var result = _catalogRepository.ExistsByTitle("Tech");
        Assert.IsTrue(result);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ExistsByTitle_ShouldThrow_WhenTitleIsEmpty()
    {
        _catalogRepository.ExistsByTitle("");
    }
    [TestMethod]
    public void CountCatalogs_ShouldReturnCorrectNumberOfCatalogs()
    {
        var catalog1 = new Catalog("Tech", "Tecnología");
        var catalog2 = new Catalog("Books", "Libros");
        _catalogRepository.Add(catalog1);
        _catalogRepository.Add(catalog2);

        var count = _catalogRepository.CountCatalogs();

        Assert.AreEqual(2, count);
    }
    [TestMethod]
    public void UpdateCatalog_ShouldUpdateTitleAndDescriptionCorrectly()
    {
        var catalog = new Catalog("OldTitle", "OldDescription");
        _catalogRepository.Add(catalog);

        var updatedCatalog = new Catalog("OldTitle", "NewDescription");

        _catalogRepository.UpdateCatalog(updatedCatalog);
        var result = _catalogRepository.GetCatalogByTitle("OldTitle");

        Assert.AreEqual("OldTitle", result.Title);
        Assert.AreEqual("NewDescription", result.Description);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void UpdateCatalog_ShouldThrow_WhenCatalogDoesNotExist()
    {
        var nonExistingCatalog = new Catalog("NonExisting", "Descripción cualquiera");
        _catalogRepository.UpdateCatalog(nonExistingCatalog);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void UpdateCatalog_ShouldThrow_WhenUpdatedCatalogIsNull()
    {
        _catalogRepository.UpdateCatalog(null);
    }


    
}