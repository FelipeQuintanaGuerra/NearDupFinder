using Domain;
using DTOs;
using Repositories;

namespace Services;

public class CatalogService
{
    private readonly CatalogRepository _catalogRepository;
    private readonly ClusterRepository _clusterRepository;


    private static bool ValidateRepository(CatalogRepository repository, ClusterRepository clusterRepository)
    {
        if (repository == null)
            throw new ArgumentNullException(nameof(repository), "CatalogRepository must not be null");
        if (clusterRepository == null)
            throw new ArgumentNullException(nameof(clusterRepository), "ClusterRepository must not be null");
        return true;
    }

    public CatalogService(CatalogRepository catalogRepository, ClusterRepository clusterRepository)
    {
        ValidateRepository(catalogRepository, clusterRepository);
        _catalogRepository = catalogRepository;
        _clusterRepository = clusterRepository;
    }

    
    public List<CatalogDTO> GetAllCatalogs()
    {
        List<CatalogDTO> catalogDTOs = new List<CatalogDTO>();
        List<Catalog> catalogs = _catalogRepository.GetAll();
        foreach (var catalog in catalogs)
        {
            CatalogDTO catalogDTO = new CatalogDTO()
            {
                Title = catalog.Title,
                Description = catalog.Description,
                Items = catalog.Items.ToList()
            };
            catalogDTOs.Add(catalogDTO);
        }
        return catalogDTOs;
    }
    
    public void DeleteCatalog(String title)
    {
        _catalogRepository.DeleteCatalogByTitle(title);
    }

    public static bool ValidateCatalogDTO(CatalogDTO catalogDTO)
    {
        if (catalogDTO == null) 
        {
            throw new ArgumentNullException("CatalogDTO must not be null");
        }
        if (catalogDTO.Title == null)
        {
            throw new ArgumentException(nameof(catalogDTO), "Title is required");
        }
        return true;
    }

    public Catalog ToEntityFromCatalogDTO(CatalogDTO catalogDTO)
    {
        ValidateCatalogDTO(catalogDTO);
        Catalog catalog = new Catalog(catalogDTO.Title, catalogDTO.Description);
        foreach (var item in catalogDTO.Items)
        {
            catalog.AddItem(item);
        }
        return catalog;
    }

    public void AddCatalog(CatalogDTO catalogDTO)
    {
        Catalog catalog = ToEntityFromCatalogDTO(catalogDTO);
        _catalogRepository.Add(catalog);
    }
    
    public CatalogDTO? GetCatalogByTitle(string title)
    {
        Catalog catalog = _catalogRepository.GetCatalogByTitle(title);
        if (catalog != null)
        {
            return new CatalogDTO()
                { Title = catalog.Title, Description = catalog.Description, Items = catalog.Items.ToList() };
        }
        else
        {
            return null;
        }
    }

    public void UpdateCatalog(string title, CatalogDTO catalogDTO)
    {
        Catalog catalog = _catalogRepository.GetCatalogByTitle(title);
        ValidateCatalogDTO(catalogDTO);
        if (catalog != null)
        {
            catalog.Update(catalogDTO.Title, catalogDTO.Description);
        }
        else
        {
            throw new ArgumentException(nameof(title), "Catalog title not found");
        }
    }
    public Cluster CreateClusterFromDuplicates(string catalogTitle, List<Item> duplicateItems)
    {
        if (string.IsNullOrWhiteSpace(catalogTitle))
            throw new ArgumentException("El título del catálogo no puede ser nulo o vacío.");

        if (duplicateItems == null || duplicateItems.Count < 2)
            throw new ArgumentException("Debe proporcionar al menos dos ítems para crear un clúster.");

        var catalog = _catalogRepository.GetCatalogByTitle(catalogTitle);
        if (catalog == null)
            throw new ArgumentException("No se encontró el catálogo especificado.");

        if (duplicateItems.Any(i => i.Catalog != catalog))
            throw new ArgumentException("Todos los ítems deben pertenecer al mismo catálogo.");

        var cluster = new Cluster(duplicateItems);
        _clusterRepository.Add(cluster);
        catalog.AddCluster(cluster);

        return cluster;
    }
    public List<ClusterDisplayDTO> GetClustersByCatalogTitle(string catalogTitle)
    {
        if (string.IsNullOrWhiteSpace(catalogTitle))
            throw new ArgumentException("El título del catálogo no puede ser nulo o vacío.");

        var catalog = _catalogRepository.GetCatalogByTitle(catalogTitle)
                      ?? throw new ArgumentException("No se encontró el catálogo especificado.");

        var clusters = _clusterRepository
            .GetAll()
            .Where(c => c.Catalog == catalog)
            .ToList();

        var clusterDTOs = clusters.Select(c => new ClusterDisplayDTO
        {
            CanonicalTitle = c.CanonicalItem.Title,
            CanonicalDescription = c.CanonicalItem.Description,
            Members = c.Members.Select(m => new ItemDisplayDTO
            {
                Title = m.Title,
                Description = m.Description,
                IsCanonical = (m == c.CanonicalItem)
            }).ToList()
        }).ToList();

        return clusterDTOs;
    }

    public List<GetItemDTO> GetCatalogItems(string title)
    {
        Catalog catalog = _catalogRepository.GetCatalogByTitle(title);
        if (catalog == null)
        {
            throw new ArgumentException(nameof(title), "Catalog must exist");
        }

        List<GetItemDTO> catalogItemsDTOs = new List<GetItemDTO>();
        foreach (var item in catalog.Items)
        {
            catalogItemsDTOs.Add(new GetItemDTO()
            {
                Id=item.Id,
                Title = item.Title,
                Brand = item.Brand,
                Model = item.Model,
                Description = item.Description,
                Category = item.Category,
                Catalog = item.Catalog,
            });
        }
        
        return catalogItemsDTOs;
    }
}