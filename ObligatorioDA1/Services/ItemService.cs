using System.Globalization;
using Domain;
using DTOs;
using Repositories;
using CsvHelper;
using CsvHelper.Configuration;


namespace Services;

public class ItemService
{
    private readonly ItemRepository _itemRepository;
    private readonly CatalogRepository _catalogRepository;

    
    public ItemService(ItemRepository itemRepository, CatalogRepository catalogRepository)
    {
        _itemRepository = itemRepository;
        _catalogRepository = catalogRepository;
    }


    public GetItemDTO GetItemById(string id)
    {
        var item = _itemRepository.GetById(id);
        ItemNotNull(item);
        return new GetItemDTO
        
        {
            Id = item.Id,
            Title = item.Title,
            Brand = item.Brand,
            Model = item.Model,
            Description = item.Description,
            Category = item.Category,
            Catalog = item.Catalog
        };
    }

    private static void ItemNotNull(Item? item)
    {
        if (item == null)
            throw new ArgumentNullException("El item seleccionado no existe");
    }

    public List<GetItemDTO> GetAllItems()
    {
        return _itemRepository.GetAll()
            .Select(item => new GetItemDTO
            {
                Id = item.Id,
                Title = item.Title,
                Brand = item.Brand,
                Model = item.Model,
                Description = item.Description,
                Category = item.Category,
                Catalog = item.Catalog
            }).ToList();
    }
    public UpdateItemDTO UpdateItem(UpdateItemDTO dto, string id)
    {
        var item = _itemRepository.GetById(id);
        ItemNotNull(item);
        
        item.Id = dto.Id;
        item.Title = dto.Title;
        item.Brand = dto.Brand;
        item.Model = dto.Model;
        item.Description = dto.Description;
        item.Category = dto.Category;
        item.Catalog = dto.Catalog;
        
        return new UpdateItemDTO
        {
            Id = item.Id,
            Title = item.Title,
            Brand = item.Brand,
            Model = item.Model,
            Description = item.Description,
            Category = item.Category,
            Catalog = item.Catalog
        };
    }
    public void CreateItem(CreateItemDTO dto)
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
            catalog
        );
        _itemRepository.Add(newItem);
        catalog.AddItem(newItem);
    }
    
    public void DeleteItem(String id)
    {
        Item itemFromRepo = _itemRepository.GetById(id);
        if (itemFromRepo != null)
        {
            string catalogTitle = itemFromRepo.Catalog.Title;
            Catalog catalog = _catalogRepository.GetCatalogByTitle(catalogTitle);
            catalog.RemoveItem(itemFromRepo);
        }
        _itemRepository.RemoveById(id);
    }
    
    public void ImportCsv(string csvPath)
    {
        if (!File.Exists(csvPath))
            throw new FileNotFoundException("No se encontró el archivo CSV.");

        using var reader = new StreamReader(csvPath);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
            MissingFieldFound = null
        });

        csv.Read();
        csv.ReadHeader();
        var expectedHeaders = new[] { "id", "titulo", "marca", "modelo", "descripción", "categoría", "catalogo" };
        var headers = csv.HeaderRecord ?? Array.Empty<string>();

        if (!expectedHeaders.SequenceEqual(headers, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Los encabezados del CSV no son válidos. Deben ser exactamente: id, titulo, marca, modelo, descripción, categoría, catalogo");

        var itemsToImport = csv.GetRecords<MapCreateItemDTO>().ToList();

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
            if (string.IsNullOrWhiteSpace(dtoMap.titulo))
                throw new ArgumentException("El campo 'titulo' es obligatorio.");
            if (string.IsNullOrWhiteSpace(dtoMap.descripción))
                throw new ArgumentException("El campo 'descripción' es obligatorio.");
            if (dtoMap.catalogo == null)
                throw new ArgumentException("El campo 'catalogo' es obligatorio.");

            var dto = new CreateItemDTO
            {
                Id = dtoMap.id,
                Title = dtoMap.titulo,
                Brand = dtoMap.marca,
                Model = dtoMap.modelo,
                Description = dtoMap.descripción,
                Category = dtoMap.categoría,
                Catalog = catalog
            };

            CreateItem(dto);
        }
    }

    private void ItemExists(string id)
    {
        if(_itemRepository.Exists(id))
            throw new ArgumentException("Ya existe un item con ese ID");
    }
}