using Domain;
using DTOs;
using Logging;
using Repositories;

namespace Services;

public class CatalogService
{
    private readonly CatalogRepository _catalogRepository;
    private readonly ClusterRepository _clusterRepository;
    private readonly NotificationRepository _notificationRepository;
    private readonly AuditLogger _auditLogger;

    private static bool ValidateRepository(CatalogRepository repository)
    {
        if (repository == null)
            throw new ArgumentNullException(nameof(repository), "CatalogRepository must not be null");
        return true;
    }
    private static bool ValidateClusterRepository(ClusterRepository repository)
    {
        if (repository == null)
            throw new ArgumentNullException(nameof(repository), "CatalogRepository must not be null");
        return true;
    }

    public CatalogService(CatalogRepository catalogRepository,AuditLogger auditLogger, ClusterRepository clusterRepository, NotificationRepository notificationRepository)
    {
        ValidateRepository(catalogRepository);
        ValidateClusterRepository(clusterRepository);
        ValidateAuditLogger(auditLogger);
        _catalogRepository = catalogRepository;
        _auditLogger = auditLogger;
        _clusterRepository = clusterRepository;
        _notificationRepository = notificationRepository;
    }
    
    private static void ValidateAuditLogger(AuditLogger _auditLogger)
    {
        if (_auditLogger == null)
        {
            throw new ArgumentNullException(nameof(_auditLogger),"AuditLogger must not be null");
        }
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
        _auditLogger.Log("Eliminacion de catalogo","Titulo: " + title);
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
        _auditLogger.Log("Alta de catalogo","Titulo: " + catalogDTO.Title + " | Descripcion: " + catalogDTO.Description);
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
            _catalogRepository.Save();
            _auditLogger.Log("Actualizacion de catalogo","Titulo Anterior: " + title + " | Nuevo Titulo: " + catalogDTO.Title + " | Descripcion Anterior: " + catalog.Description + " | Nueva Descripcion: " + catalogDTO.Description);
        }
        else
        {
            throw new ArgumentException(nameof(title), "Catalog title not found");
        }
    }    
    public List<ItemDTO> GetCatalogItems(string title)
    {
        Catalog catalog = _catalogRepository.GetCatalogByTitle(title);
        if (catalog == null)
        {
            throw new ArgumentException(nameof(title), "Catalog must exist");
        }

        List<ItemDTO> catalogItemsDTOs = new List<ItemDTO>();
        foreach (var item in catalog.Items)
        {
            catalogItemsDTOs.Add(ItemDTO.FromEntity(item));
        }
        
        return catalogItemsDTOs;
    }
    
    public List<Duplicate> GetCatalogDuplicates(string catalogTitle)
    {
        var catalog = _catalogRepository.GetCatalogByTitle(catalogTitle);

        if (catalog == null)
            throw new ArgumentException($"No existe un catálogo con el título '{catalogTitle}'.");

        return catalog.Duplicates;
    }

    public List<Cluster> GetCatalogClusters(string catalogTitle)
    {
        var catalog = _catalogRepository.GetCatalogByTitle(catalogTitle);

        if (catalog == null)
            throw new ArgumentException($"No existe un catálogo con el título '{catalogTitle}'.");

        return catalog._clusters;
    }


    public void CheckClusters(Item item1, Item item2, Catalog catalog)
    {
        bool anyAdded = false;
        List<Cluster> Clusters = GetCatalogClusters(catalog.Title);
        _auditLogger.Log("Confirmacion de duplicado","Catalogo afectado: " + catalog.Title + 
                                                     " | ID Item 1: " + item1.Id + " | Titulo Item 1: " + item1.Title + 
                                                     " | ID Item 2: " + item2.Id + " | Titulo Item 2: " + item2.Title );
        foreach (var cluster in Clusters)
        {
            bool item1InCluster = cluster.Members.Contains(item1);
            bool item2InCluster = cluster.Members.Contains(item2);

            if (item1InCluster && item2InCluster)
            {
                anyAdded = true;
                break;

            }
            else if (item1InCluster && !item2InCluster)
            {
                cluster.Members.Add(item2);
                anyAdded = true;
                _auditLogger.Log("Union de cluster","Catalogo afectado: " + catalog.Title + 
                                                                     " | ID Item 1: " + item1.Id + " | Titulo Item 1: " + item1.Title + 
                                                                     " | ID Item 2: " + item2.Id + " | Titulo Item 2: " + item2.Title + 
                                                                     " | Item canonico de cluster: " + cluster.CanonicalItem.Id );
                break;
            }
            else if (item2InCluster && !item1InCluster)
            {
                cluster.Members.Add(item1);
                anyAdded = true;
                _auditLogger.Log("Union de cluster","Catalogo afectado: " + catalog.Title + 
                                                    " | ID Item 1: " + item1.Id + " | Titulo Item 1: " + item1.Title + 
                                                    " | ID Item 2: " + item2.Id + " | Titulo Item 2: " + item2.Title + 
                                                    " | Item canonico de cluster: " + cluster.CanonicalItem.Id );
                break;
            }
        }
        if (!anyAdded)
        {
            var newCluster = new Cluster(new List<Item> {item1, item2});
            catalog.AddCluster(newCluster);
            _clusterRepository.Add(newCluster);
            _clusterRepository.Save();
            _auditLogger.Log("Creacion de cluster de duplicados","Catalogo afectado: " + catalog.Title + 
                                                                 " | ID Item 1: " + item1.Id + " | Titulo Item 1: " + item1.Title + 
                                                                 " | ID Item 2: " + item2.Id + " | Titulo Item 2: " + item2.Title + 
                                                                 " | Item canonico de cluster: " + newCluster.CanonicalItem.Id );
        }
    }
    public List<ItemDTO> CheckClustersAndReturnClusterMembers(string catalogTitle, string itemId1, string itemId2)
    {
        var catalog = _catalogRepository.GetCatalogByTitle(catalogTitle);
        if (catalog == null) throw new ArgumentException($"No existe un catálogo con el título '{catalogTitle}'.");

        var item1 = catalog.Items.First(i => i.Id == itemId1);
        var item2 = catalog.Items.First(i => i.Id == itemId2);

        var together = catalog._clusters.FirstOrDefault(c => c.Members.Contains(item1) && c.Members.Contains(item2));
        if (together != null)
            return together.Members.Select(ItemDTO.FromEntity).ToList();

        var partial = catalog._clusters.FirstOrDefault(c => c.Members.Contains(item1) || c.Members.Contains(item2));
        if (partial != null)
        {
            CheckClusters(item1, item2, catalog);
            var affected = catalog._clusters.First(c => c.Members.Contains(item1) && c.Members.Contains(item2));
            return affected.Members.Select(ItemDTO.FromEntity).ToList();
        }

        CheckClusters(item1, item2, catalog);
        var created = catalog._clusters.First(c => c.Members.Contains(item1) && c.Members.Contains(item2));
        return created.Members.Select(ItemDTO.FromEntity).ToList();
    }
    
    public void ConfigureCanonicalForCluster(string catalogTitle, string? selectedItemIdOrNull, decimal price, int minStockThreshold, User creator)
    {
        var catalog = _catalogRepository.GetCatalogByTitle(catalogTitle);
        if (catalog == null)
            throw new ArgumentException($"No existe un catálogo con el título '{catalogTitle}'.");

        Cluster? cluster = null;

        if (!string.IsNullOrWhiteSpace(selectedItemIdOrNull))
        {
            cluster = catalog._clusters
                .FirstOrDefault(c => c.Members.Any(i => i.Id == selectedItemIdOrNull));

            if (cluster == null)
                throw new ArgumentException("No se encontró un clúster para configurar.");

            var selectedItem = cluster.Members.First(i => i.Id == selectedItemIdOrNull);
            string? imageBase64 = selectedItem.ImageBase64;
            cluster.ConfigureCanonical(imageBase64, price, minStockThreshold, creator);
        }
        else
        {
            cluster = catalog._clusters.FirstOrDefault();
            if (cluster == null)
                throw new InvalidOperationException("No hay clústeres para configurar.");

            cluster.ConfigureCanonical(null, price, minStockThreshold, creator);
        }
        
        

        _auditLogger.Log("Configuración de canónico",
            "Catálogo: " + catalog.Title +
            " | Precio: " + price +
            " | Umbral stock mínimo: " + minStockThreshold);
    }




    public List<ItemDTO> GetCanonicalAndUnclusteredItems(string catalogTitle)
    {
        List<Cluster> clusters = GetCatalogClusters(catalogTitle);
        List<ItemDTO> itemList = new List<ItemDTO>();
        foreach (var cluster in clusters)
        {
            int totalStock = cluster.Members.Sum(i => i.Stock);
            ItemDTO canonicalDTO = ItemDTO.FromEntity(cluster.CanonicalItem);
            canonicalDTO.Stock = totalStock;
            itemList.Add(canonicalDTO);
        }
        
        List<ItemDTO> allItems = GetCatalogItems(catalogTitle);
        var clusteredItemIds = clusters
            .SelectMany(c => c.Members)
            .Select(i => i.Id)
            .ToHashSet();

        var unclusteredItems = allItems
            .Where(i => !clusteredItemIds.Contains(i.Id));
        
        return itemList.Concat(unclusteredItems).ToList();
    }
    public List<ItemDTO> GetCanonicalItems(string catalogTitle)
    {
        List<Cluster> clusters = GetCatalogClusters(catalogTitle);
        List<ItemDTO> itemList = new List<ItemDTO>();
        foreach (var cluster in clusters)
        {
            int totalStock = cluster.Members.Sum(i => i.Stock);
            ItemDTO canonicalDTO = ItemDTO.FromEntity(cluster.CanonicalItem);
            canonicalDTO.Stock = totalStock;
            itemList.Add(canonicalDTO);
        }

        return itemList;
    }
    public Cluster? GetClusterByCanonicalItemId(string catalogTitle, string canonicalItemId)
    {
        var catalog = _catalogRepository.GetCatalogByTitle(catalogTitle);

        if (catalog == null)
            throw new ArgumentException($"No existe un catálogo con el título '{catalogTitle}'.");

        return catalog._clusters
            .FirstOrDefault(c => c.CanonicalItem.Id == canonicalItemId);
    }
    
    public void TakeStockCluster(ItemDTO canonicalDto, int amount)
    {
        var catalog = _catalogRepository.GetCatalogByTitle(canonicalDto.Catalog.Title);
        if (catalog == null)
            throw new ArgumentException("El item no tiene un catalogo asociado");

        Cluster cluster  = GetClusterByCanonicalItemId(catalog.Title, canonicalDto.Id);
        TakeStock(cluster, amount);
    }
    public void TakeStock(Cluster cluster, int amount)
    {
        Boolean notified = false;
                
        if (cluster.CanonicalStock <= cluster.MinStockThreshold)
            notified = true;
                
        if (amount <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a 0.");
            
        if (amount > cluster.CanonicalStock)
            throw new InvalidOperationException(
                $"El clúster no tiene suficiente stock. Disponible: {cluster.CanonicalStock}."
            );

        var ordered = cluster.Members.OrderBy(m => m.Stock).ToList();
    
        int remaining = amount;

        foreach (var item in ordered)
        {
            if (remaining == 0)
                break;

            int takeFromThis = Math.Min(item.Stock, remaining);
            item.Stock -= takeFromThis;
            remaining -= takeFromThis;
        }

        if ((cluster.CanonicalStock <= cluster.MinStockThreshold) && !notified)
        {
            Notification notification =
                new Notification(cluster.Creator, "En el catalogo " + cluster.Members[0].Catalog + " el stock del cluster " + cluster.CanonicalItem.Title + ", id: (" + cluster.CanonicalItem.Id + ") es menor que el umbral: " + cluster.MinStockThreshold);
            cluster.Creator.AddNotification(notification);
            _notificationRepository.Add(notification);
        }
    }
    
    
}