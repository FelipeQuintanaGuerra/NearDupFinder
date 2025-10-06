namespace Repositories;
using Domain;


public class ItemRepository
{
    private static Dictionary<int, Item> _items = new();
    public void Clear()
    {
        _items.Clear();
    }

}