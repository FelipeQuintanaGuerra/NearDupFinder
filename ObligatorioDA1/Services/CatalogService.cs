using Domain;
using DTOs;
using Repositories;

namespace Services;

public class CatalogService
{
    private readonly CatalogRepository _catalogRepository;

    private static bool ValidateRepository(CatalogRepository repository)
    {
        if (repository == null)
        {
            throw new ArgumentNullException(nameof(repository), "Repository must not be null");
        }
        return true;
    }

    public CatalogService(CatalogRepository catalogRepository)
    {
        if (ValidateRepository(catalogRepository))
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

    public Catalog ToEntityFromCatalogDTO(CatalogDTO catalogDTO)
    {
        if (catalogDTO != null)
        {
            return new Catalog(catalogDTO.Title, catalogDTO.Description);            
        }
        else
        {
            throw new ArgumentNullException("CatalogDTO must not be null");
        }
    }

    public void AddCatalog(CatalogDTO catalogDTO)
    {
        Catalog catalog = ToEntityFromCatalogDTO(catalogDTO);
        _catalogRepository.Add(catalog);
    }
}