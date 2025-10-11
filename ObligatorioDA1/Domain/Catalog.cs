namespace Domain;

public class Catalog
{
    public string Title { get; private set; }
    public string Description { get; private set; }
    
    private readonly List<Item> _items = new();
    public IReadOnlyCollection<Item> Items => _items.AsReadOnly();
    
    private int _nextItemId = 1;
    public Catalog(string title, string description)
    {
        ValidateTitle(title);
        ValidateDescription(description);
        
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
    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrEmpty(title))
            throw new NullReferenceException("El título no puede estar vacío.");

        if (title.Length > 120)
            throw new ArgumentException("El título es más largo de lo permitido (120)");
    }
    private static void ValidateDescription(string description)
    {
        if (string.IsNullOrEmpty(description))
            throw new NullReferenceException("La descripción no puede estar vacía.");

        if (description.Length > 400)
            throw new ArgumentException("La descripción es más larga de lo permitido (400)");
    }
    
    public void Update(string newTitle, string newDescription)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
            throw new ArgumentNullException(nameof(newTitle), "El título no puede estar vacío.");

        if (string.IsNullOrWhiteSpace(newDescription))
            throw new ArgumentNullException(nameof(newDescription), "La descripción no puede estar vacía.");

        if (newTitle.Length > 120)
            throw new ArgumentException("El título supera los 120 caracteres permitidos.");

        if (newDescription.Length > 400)
            throw new ArgumentException("La descripción supera los 400 caracteres permitidos.");

        Title = newTitle;
        Description = newDescription;
    }
}