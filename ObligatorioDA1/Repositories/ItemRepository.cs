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

    public Item? GetById(int id)
    {
       return _items.Find(x => x.Id == id);
    }
    public void RemoveById(int id)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item == null)
        {
            throw new Exception("El item no existe");
        }
        _items.Remove(item);
    }

}