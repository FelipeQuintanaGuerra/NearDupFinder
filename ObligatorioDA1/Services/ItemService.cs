using Domain;
using DTOs;
using Repositories;

namespace Services;

public class ItemService
{
    private readonly ItemRepository _itemRepository;

    public ItemService(ItemRepository itemRepository)
    {
        _itemRepository = itemRepository;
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
        if(_itemRepository.Exists(dto.Id))
            throw new ArgumentException("Ya existe un item con ese ID");
        
        var newItem = new Item(
            dto.Id,
            dto.Title,
            dto.Brand,
            dto.Model,
            dto.Description,
            dto.Category,
            dto.Catalog
        );
        _itemRepository.Add(newItem);
    }
    
    public void DeleteItem(String id)
    {
        _itemRepository.RemoveById(id);
    }

}