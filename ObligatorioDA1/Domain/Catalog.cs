namespace Domain;

public class Catalog
{
    public string Title { get;}
    public string Description { get;}
    
    private readonly List<Item> _items = new();
    public IReadOnlyCollection<Item> Items => _items.AsReadOnly();
    
    private int _nextItemId = 1;
    public Catalog(string title, string description)
    {
        //Validadores titulo
        if (title == "")
            throw new NullReferenceException("El titulo no puede estar vacío.");
        if (title.Length > 120)
            throw new ArgumentException("El titulo es mas largo de lo permitido (120)");

        //Validadores descripcion
        if (description == "")
            throw new NullReferenceException("La descripcion no puede estar vacía.");
        if (description.Length > 400)
            throw new ArgumentException("La marca es mas larga de lo permitido (400)");

        
        Title = title;
        Description = description;
    }
    public Item AddItem(Item item)
    {
        if (item is null)
            throw new ArgumentNullException(nameof(item), "El ítem no puede ser nulo.");
        _items.Add(item);
        return item;
    }
    public void RemoveItem(Item item)
    {
        if (item is null)
            throw new ArgumentNullException(nameof(item), "El ítem no puede ser nulo.");

        if (!_items.Contains(item))
            throw new ArgumentException("El ítem no existe en este catálogo.");

        _items.Remove(item);
    }
    

}