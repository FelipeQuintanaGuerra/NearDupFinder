namespace Domain;

public class Catalog
{
    public string Title { get; private set; }
    public string Description { get; private set; }
    
    private readonly List<Cluster> _clusters = new();
    public IReadOnlyCollection<Cluster> Clusters => _clusters.AsReadOnly();
    
    private readonly List<Item> _items = new();
    public IReadOnlyCollection<Item> Items => _items.AsReadOnly();
    public List<Duplicate> Duplicates = new();
    
    public Catalog(string title, string description)
    {
        ValidateTitle(title);
        ValidateDescription(description);
        
        Title = title;
        Description = description;
    }
    
    public void AddCluster(Cluster cluster)
    {
        if (cluster == null)
            throw new ArgumentNullException(nameof(cluster), "El clúster no puede ser nulo.");

        if (cluster.Catalog != this)
            throw new ArgumentException("El clúster no pertenece a este catálogo.");

        if (_clusters.Contains(cluster))
            throw new ArgumentException("El clúster ya fue agregado a este catálogo.");

        _clusters.Add(cluster);
    }
    

    public void AddDuplicate(Duplicate duplicate)
    {
        if (duplicate is null)
            throw new ArgumentNullException("El duplicado no puede ser nulo.");
        if (Duplicates.Contains(duplicate))
            throw new ArgumentException("El duplicado ya esta registrado en el catalogo");
        Duplicates.Add(duplicate);
    }

    public void RemoveDuplicate(Duplicate duplicate)
    {
        if (duplicate is null)
            throw new ArgumentNullException("El duplicado no puede ser nulo.");
        if (!Duplicates.Contains(duplicate))
            throw new ArgumentException("El duplicado ya esta registrado en el catalogo");
        Duplicates.Remove(duplicate);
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
        if (description.Length > 400)
            throw new ArgumentException("La descripción es más larga de lo permitido (400)");
    }
    
    public void Update(string newTitle, string newDescription)
    {
        ValidateTitle(newTitle);
        ValidateDescription(newDescription);
        Title = newTitle;
        Description = newDescription;
    }

}