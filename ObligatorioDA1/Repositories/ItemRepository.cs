namespace Repositories;
using Domain;


public class ItemRepository
{
    private static List<Item> _items = new();
    public void Clear()
    {
        _items.Clear();
    }
    public void Add(Item item)
    {
        _items.Add(item);
    }

    public List<Item> GetAll()
    {
        return _items;
    }
}