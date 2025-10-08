using Domain;
using Repositories;

namespace Services;

public class CatalogService
{
    private readonly CatalogRepository _catalogRepository;
    
    public CatalogService(CatalogRepository catalogRepository)
    {
        if (catalogRepository == null)
        {
            throw new ArgumentNullException(nameof(catalogRepository), "Repository must not be null");
        }
        else
        {
            _catalogRepository = catalogRepository;
        }
    }
    
    public List<Catalog> GetAllCatalogs()
    {
        return _catalogRepository.GetAll();
    }
    
    public void AddCatalog(Catalog catalog)
    {
        _catalogRepository.Add(catalog);
    }
    
    public void DeleteCatalog(String title)
    {
        _catalogRepository.DeleteCatalogByTitle(title);
    }
}