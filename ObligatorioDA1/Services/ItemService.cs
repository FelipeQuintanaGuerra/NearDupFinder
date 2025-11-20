using System.Diagnostics;
using System.Globalization;
using Domain;
using DTOs;
using Repositories;
using CsvHelper;
using CsvHelper.Configuration;
using Logging;


namespace Services;

public class ItemService
{
    private readonly ItemRepository _itemRepository;
    private readonly CatalogRepository _catalogRepository;
    private readonly DuplicateRepository _duplicateRepository;
    private readonly NotificationRepository _notificationRepository;
    private readonly AuditLogger _auditLogger;

    public ItemService(ItemRepository itemRepository, CatalogRepository catalogRepository, AuditLogger auditLogger,
        DuplicateRepository duplicateRepository, NotificationRepository notificationRepository)
    {
        ValidateItemRepository(itemRepository);
        ValidateCatalogRepository(catalogRepository);
        ValidateAuditLogger(auditLogger);
        ValidateDuplicateRepository(duplicateRepository);
        _auditLogger = auditLogger;
        _itemRepository = itemRepository;
        _catalogRepository = catalogRepository;
        _duplicateRepository = duplicateRepository;
        _notificationRepository = notificationRepository;
    }

    private static void ValidateAuditLogger(AuditLogger auditLogger)
    {
        if (auditLogger == null)
        {
            throw new ArgumentNullException(nameof(auditLogger), "Audit logger cannot be null");
        }
    }

    private static void ValidateDuplicateRepository(DuplicateRepository duplicateRepository)
    {
        if (duplicateRepository == null)
        {
            throw new ArgumentNullException(nameof(duplicateRepository), "Duplicate repository cannot be null");
        }
    }

    private static void ValidateCatalogRepository(CatalogRepository catalogRepository)
    {
        if (catalogRepository == null)
        {
            throw new ArgumentNullException(nameof(catalogRepository), "Catalog repository cannot be null");
        }
    }

    private static void ValidateItemRepository(ItemRepository itemRepository)
    {
        if (itemRepository == null)
        {
            throw new ArgumentNullException(nameof(itemRepository), "Item repository cannot be null");
        }
    }


    public ItemDTO GetItemById(string id)
    {
        var item = _itemRepository.GetById(id);
        ItemNotNull(item);
        return ItemDTO.FromEntity(item);
    }

    private static void ItemNotNull(Item? item)
    {
        if (item == null)
            throw new ArgumentNullException("El item seleccionado no existe");
    }

    public List<ItemDTO> GetAllItems()
    {
        return _itemRepository.GetAll()
            .Select(item => ItemDTO.FromEntity(item)).ToList();
    }

    public void UpdateItem(ItemDTO dto, string id)
    {
        var item = _itemRepository.GetById(id);
        Catalog catalog = _catalogRepository.GetCatalogByTitle(dto.Catalog.Title);
        ItemNotNull(item);

        string detail = GenerateUpdateLogDetail(item, dto);

        item.Title = dto.Title;
        item.Brand = dto.Brand;
        item.Model = dto.Model;
        item.Description = dto.Description;
        item.Category = dto.Category;
        item.Price = dto.Price;
        item.Stock = dto.Stock;
        item.ImageBase64 = dto.ImageBase64;
        item.Catalog = dto.Catalog;

        _auditLogger.Log("Modificacion de item", detail);

        var stopwatch = Stopwatch.StartNew();

        int comparisions = 0;
        int detected = 0;

        foreach (var existingItem in dto.Catalog.Items)
        {
            if (existingItem.Id == item.Id) continue;
            comparisions++;
            var detectionResult = DuplicateDetector.Compare(item, existingItem);
            if (detectionResult.Score >= 0.6)
            {
                var duplicate = new Duplicate(item, existingItem);
                catalog.AddDuplicate(duplicate);
                _duplicateRepository.Add(duplicate);
                detected++;
            }
        }

        stopwatch.Stop();
        double seconds = stopwatch.Elapsed.TotalSeconds;

        _auditLogger.Log("Deteccion automatica de duplicados", "Catalogo: " + dto.Catalog.Title +
                                                               " | ID item modificado: " +
                                                               id + " | Titulo item modificado: " + dto.Title +
                                                               " | Duracion: " +
                                                               seconds + " | Comparaciones: " + comparisions +
                                                               " | Posibles duplicados: " + detected);

    }

    private string GenerateUpdateLogDetail(Item item, ItemDTO dto)
    {
        string result = "ID de item modificado: " + item.Id;

        if (item.Title != dto.Title)
        {
            result = result + " | Titulo anterior: " + item.Title + " | Nuevo titulo: " + dto.Title;
        }

        if (item.Brand != dto.Brand)
        {
            result = result + " | Marca anterior: " + item.Brand + " | Nueva marca: " + dto.Brand;
        }

        if (item.Model != dto.Model)
        {
            result = result + " | Modelo anterior: " + item.Model + " | Nuevo modelo: " + dto.Model;
        }

        if (item.Description != dto.Description)
        {
            result = result + " | Descripcion anterior: " + item.Description + " | Nueva descripcion: " +
                     dto.Description;
        }

        if (item.Category != dto.Category)
        {
            result = result + " | Categoria anterior: " + item.Category + " | Nueva Categoria: " + dto.Category;
        }

        if (item.Price != dto.Price)
        {
            result = result + " | Precio anterior: " + item.Price + " | Nuevo precio: " + dto.Price;
        }

        if (item.Stock != dto.Stock)
        {
            result = result + " | Stock anterior: " + item.Stock + " | Nuevo stock: " + dto.Stock;
        }

        if (item.Catalog.Title != dto.Catalog.Title)
        {
            result = result + " | Catalogo anterior: " + item.Catalog.Title + " | Nuevo catalogo: " + dto.Catalog.Title;
        }

        return result;
    }

    public void CreateItem(ItemDTO dto)
    {
        ItemExists(dto.Id);
        Catalog catalog = _catalogRepository.GetCatalogByTitle(dto.Catalog.Title);

        var newItem = new Item(
            dto.Id,
            dto.Title,
            dto.Brand,
            dto.Model,
            dto.Description,
            dto.Category,
            dto.Price,
            dto.Stock,
            dto.ImageBase64,
            catalog,
            dto.Creator);

        catalog.AddItem(newItem);

        var stopwatch = Stopwatch.StartNew();

        int comparisions = 0;
        int detected = 0;

        foreach (var existingItem in catalog.Items)
        {
            if (existingItem.Id == newItem.Id) continue;
            comparisions++;

            var detectionResult = DuplicateDetector.Compare(newItem, existingItem);
            if (detectionResult.Score >= 0.6)
            {
                var duplicate = new Duplicate(newItem, existingItem);
                catalog.AddDuplicate(duplicate);
                //_duplicateRepository.Add(duplicate);
                detected++;
            }
        }

        stopwatch.Stop();
        double seconds = stopwatch.Elapsed.TotalSeconds;

        string imageLogDetail = GenerateImageCreationLogDetail(dto.ImageBase64);

        _auditLogger.Log("Creacion de item", "ID: " + dto.Id + " | Titulo: " + dto.Title +
                                             " | Marca: " + dto.Brand + " | Modelo: " + dto.Model +
                                             " | Descripcion: " + dto.Description + " | Categoria: " + dto.Category +
                                             " | Precio: " + dto.Price + " | Stock: " + dto.Stock + imageLogDetail +
                                             " | Catalogo: " + dto.Catalog.Title);

        _auditLogger.Log("Deteccion automatica de duplicados", "Catalogo: " + dto.Catalog.Title +
                                                               " | ID item creado: " +
                                                               dto.Id + " | Titulo item creado: " + dto.Title +
                                                               " | Duracion: " +
                                                               seconds + " | Comparaciones: " + comparisions +
                                                               " | Posibles duplicados: " + detected);

        _itemRepository.Add(newItem);
    }

    private string GenerateImageCreationLogDetail(string? base64)
    {
        if (base64 == null)
        {
            return " | Sin imagen";
        }
        else
        {
            return "";
        }
    }

    public void DeleteItem(String id)
    {
        Item itemFromRepo = _itemRepository.GetById(id);
        if (itemFromRepo != null)
        {
            string catalogTitle = itemFromRepo.Catalog.Title;
            Catalog catalog = _catalogRepository.GetCatalogByTitle(catalogTitle);
            catalog.RemoveItem(itemFromRepo);

            List<Duplicate> duplicates = new List<Duplicate>();
            duplicates = catalog.Duplicates.Where(d => d.Item1.Id.Equals(id) || d.Item2.Id.Equals(id)).ToList();
            foreach (var duplicate in duplicates)
            {
                catalog.RemoveDuplicate(duplicate);
                _duplicateRepository.Remove(duplicate);
            }


            _auditLogger.Log("Eliminacion de item",
                "Id: " + id + " | Titulo: " + itemFromRepo.Title + " | Catalogo: " + catalog.Title);
        }
        //_itemRepository.RemoveById(id);
    }

    public void ImportCsvFromContent(string csvContent, User creator)
    {
        using var reader = new StringReader(csvContent);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
            MissingFieldFound = null
        });

        csv.Read();
        csv.ReadHeader();
        var expectedHeaders = new[]
            { "id", "titulo", "marca", "modelo", "descripción", "categoría", "precio", "stock", "imagen", "catalogo" };
        var headers = csv.HeaderRecord ?? Array.Empty<string>();

        if (!expectedHeaders.SequenceEqual(headers, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Encabezados inválidos.");

        var itemsToImport = csv.GetRecords<MapItemDTO>().ToList();

        if (itemsToImport.Count > 15)
            throw new ArgumentException("Solo se permite importar hasta 15 ítems por archivo.");

        foreach (var dtoMap in itemsToImport)
        {
            Catalog catalog;
            if (_catalogRepository.Exists(dtoMap.catalogo))
            {
                catalog = _catalogRepository.GetCatalogByTitle(dtoMap.catalogo);
            }
            else
            {
                catalog = new Catalog(dtoMap.catalogo, "Importado desde CSV");
                _catalogRepository.Add(catalog);
            }

            var uniqueId = GenerateUniqueId(dtoMap.id, catalog);
            var dto = new ItemDTO
            {
                Id = uniqueId,
                Title = dtoMap.titulo,
                Brand = dtoMap.marca,
                Model = dtoMap.modelo,
                Description = dtoMap.descripción,
                Category = dtoMap.categoría,
                Price = dtoMap.precio,
                Stock = dtoMap.stock,
                ImageBase64 = dtoMap.imagen,
                Catalog = catalog,
                Creator = creator
            };

            CreateItem(dto);
        }
    }

    private string GenerateUniqueId(string id, Catalog catalog)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            int aux = 0;
            while (catalog.Items.Any(i => i.Id == aux.ToString()))
                aux++;

            return aux.ToString();
        }

        string newId = id;
        int counter = 0;
        while (catalog.Items.Any(i => i.Id == newId))
        {
            newId = $"{id}_{counter}";
            counter++;
        }

        return newId;
    }

    private void ItemExists(string id)
    {
        if (_itemRepository.Exists(id))
            throw new ArgumentException("Ya existe un item con ese ID");
    }

    public void TakeStockItem(ItemDTO itemDto, int amount)
    {
        var catalog = _catalogRepository.GetCatalogByTitle(itemDto.Catalog.Title);
        if (catalog == null)
            throw new ArgumentException("El item no tiene un catalogo asociado");

        Item item = catalog.Items.FirstOrDefault(i => i.Id == itemDto.Id);
        TakeStock(item, amount, false);
        itemDto.Stock -= amount;
    }

    public void TakeStock(Item item, int amount, bool clustered)
    {
        bool notified = false;
        if (item.Stock <= 5)
            notified = true;
        if (amount > item.Stock)
            throw new ArgumentException("No se puede reservar mas que el stock del item");
        item.Stock -= amount;
        if ((item.Stock <= 5) && !notified && !clustered)
        {
            Notification notification =
                new Notification(item.Creator,
                    "En el catalogo "+ item.Catalog.Title + " el stock del item" + item.Title + ", id: (" + item.Id + ") es menor que 5");
            item.Creator.AddNotification(notification);
            _notificationRepository.Add(notification);
        }
    }
}