namespace Domain;

public class Cluster
{
    public Catalog Catalog { get; }
    public Item CanonicalItem { get; private set; }

    private readonly List<Item> _members = new();
    public IReadOnlyCollection<Item> Members => _members.AsReadOnly();

    public Cluster(Catalog catalog, Item firstItem)
    {
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog), "El catálogo no puede ser nulo.");
        if (firstItem == null)
            throw new ArgumentNullException(nameof(firstItem), "El ítem no puede ser nulo.");
        if (firstItem.Catalog != catalog)
            throw new ArgumentException("El ítem no pertenece al catálogo del clúster.");

        Catalog = catalog;
        CanonicalItem = firstItem;
        _members.Add(firstItem);
    }
    public void AddItemCluster(Item item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item), "El ítem no puede ser nulo.");
        if (item.Catalog != Catalog)
            throw new ArgumentException("El ítem no pertenece al catálogo del clúster.");
        if (_members.Contains(item))
            throw new ArgumentException("El ítem ya está en el clúster.");

        _members.Add(item);
    }
    
    public void RecalculateCanonical()
    {
        CanonicalItem = _members
            .OrderByDescending(i => i.Description.Length)
            .ThenByDescending(i => i.Title.Length)
            .ThenBy(i => i.Id)
            .First();
    }


}