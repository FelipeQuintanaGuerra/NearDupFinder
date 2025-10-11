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

    public GetItemDTO GetItemById(int id)
    {
        var item = _itemRepository.GetById(id);
        if (item == null)
            throw new ArgumentNullException("El item seleccionado no existe");
        return new GetItemDTO
        
        {
            Id = item.Id,
            Title = item.Title,
            Brand = item.Brand,
            Model = item.Model,
            Category = item.Category,
            Catalog = item.Catalog
        };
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
                Category = item.Category,
                Catalog = item.Catalog
            }).ToList();
    }
}