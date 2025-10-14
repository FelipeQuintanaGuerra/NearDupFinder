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
    CatalogDTO catalogDTO;
    
    [TestInitialize]
    public void OnInitialize()
    {
        catalogRepository = new CatalogRepository();
        catalogService = new CatalogService(catalogRepository);
        catalog = new Catalog("CatalogTitle","CatalogDescription");
        catalog.AddItem(new Item("1","Item Title","Item Brand","Item Model", "Item Description", "Item Category",catalog));
        catalogDTO = new CatalogDTO(){ Title="CatalogDTOTitle", Description="CatalogDTODescription", Items = new List<Item>(){catalog.Items.First()}};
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
    public void CatalogService_DeleteCatalog_DeletesCatalogCorrectly()
    {
        catalogService.AddCatalog(catalogDTO);
        catalogService.DeleteCatalog(catalogDTO.Title);
        Assert.IsFalse(catalogService.GetAllCatalogs().Contains(catalogDTO));
    }
    
    [TestMethod]
    public void CatalogService_ToEntityFromCatalogDTO_ReturnsCatalogCorrectly()
    {
        Catalog entityCatalog = catalogService.ToEntityFromCatalogDTO(catalogDTO);
        Assert.AreEqual(catalogDTO.Title, entityCatalog.Title);
        Assert.AreEqual(catalogDTO.Description, entityCatalog.Description);
    }
    
    [TestMethod]
    public void CatalogService_AddCatalog_StoresCatalogCorrectlyFromDTO()
    {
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
        CatalogDTO defaultCatalogDTO = new CatalogDTO(){};
        catalogService.ToEntityFromCatalogDTO(defaultCatalogDTO);
    }
    
    [TestMethod]
    public void CatalogService_GetAllCatalogs_ReturnsCatalogDTOList()
    {
        Assert.IsInstanceOfType<List<CatalogDTO>>(catalogService.GetAllCatalogs());
    }
    
    [TestMethod]
    public void CatalogService_GetCatalogByTitle_ReturnsCatalogDTOCorrectly()
    {
        catalogService.AddCatalog(catalogDTO);
        CatalogDTO result = catalogService.GetCatalogByTitle(catalogDTO.Title);
        Assert.AreEqual(catalogDTO.Title, result.Title);
        Assert.AreEqual(catalogDTO.Description, result.Description);
        CollectionAssert.AreEqual(catalogDTO.Items, result.Items);
    }
    
    [TestMethod]
    public void CatalogService_UpdateCatalog_UpdateCatalogCorrectly()
    {
        catalogService.AddCatalog(catalogDTO);
        CatalogDTO catalogUpdateDTO = new CatalogDTO()
        {
            Title = "UpdateCatalogTitle",
            Description = "UpdateCatalogDescription"
        };
        catalogService.UpdateCatalog(catalogDTO.Title, catalogUpdateDTO);
        CatalogDTO result = catalogService.GetCatalogByTitle(catalogUpdateDTO.Title);
        Assert.IsNull(catalogService.GetCatalogByTitle(catalogDTO.Title));
        Assert.AreEqual(catalogUpdateDTO.Title, result.Title);
        Assert.AreEqual(catalogUpdateDTO.Description, result.Description);
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void CatalogService_UpdateCatalog_TitleNotFoundThrowsException()
    {
        catalogService.UpdateCatalog(catalogDTO.Title, catalogDTO);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void CatalogService_UpdateCatalog_NullCatalogDTOThrowsException()
    {
        catalogService.AddCatalog(catalogDTO);
        catalogService.UpdateCatalog(catalogDTO.Title, null);
    }
    
    [TestMethod]
    public void CatalogService_GetCatalogItems_ReturnsCatalogItemDTOsList()
    {
        catalogRepository.Add(catalog);
        List<GetItemDTO> itemList = catalogService.GetCatalogItems(catalog.Title);
        Assert.AreEqual(catalog.Items.Count,itemList.Count);
        Assert.AreEqual(catalog.Items.First().Title, itemList[0].Title);
        Assert.AreEqual(catalog.Items.First().Id, itemList[0].Id);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CatalogService_GetCatalogItems_NonExistingCatalogThrowsException()
    {
        catalogService.GetCatalogItems("NonExisting");
    }
}