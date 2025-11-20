using Domain;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace RepositoriesTests;

[TestClass]
public class CatalogRepositoryTests
{
    private SqlContext _context;
    CatalogRepository catalogRepository;
    Catalog catalog;
    
    [TestInitialize]
    public void OnInitialize()
    {
        var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
        optionBuilder.UseInMemoryDatabase("TestDB");
        _context = new SqlContext(optionBuilder.Options);
        _context.Catalogs.RemoveRange(_context.Catalogs);
        _context.SaveChanges();
        catalogRepository = new CatalogRepository(_context);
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
    public void CatalogRepository_Add_AddsCorrectly()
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
    [TestMethod]
    public void CatalogRepository_Clear_RemovesAllCatalogs()
    {
        var catalog2 = new Catalog("Tech", "Tecnología");
        catalogRepository.Add(catalog);
        catalogRepository.Add(catalog2);

        catalogRepository.Clear();
        Assert.AreEqual(0, catalogRepository.GetAll().Count);
    }
    [TestMethod]
    public void CatalogRepository_Update_UpdatesCatalogCorrectly()
    {
        catalogRepository.Add(catalog);

        string newTitle = "NewTitle";
        string newDescription = "NewDescription";

        catalogRepository.Update(catalog, newTitle, newDescription);

        var updatedCatalog = catalogRepository.GetCatalogByTitle(newTitle);

        Assert.IsNotNull(updatedCatalog);
        Assert.AreEqual(newTitle, updatedCatalog.Title);
        Assert.AreEqual(newDescription, updatedCatalog.Description);
    }

}