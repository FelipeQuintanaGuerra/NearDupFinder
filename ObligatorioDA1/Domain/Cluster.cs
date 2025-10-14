namespace Domain;

public class Cluster
{
    private readonly Catalog _catalog;
    internal readonly List<Item> _members = new();

    public Item CanonicalItem { get; set; }
    public Catalog Catalog => _catalog;
    public IReadOnlyCollection<Item> Members => _members.AsReadOnly();

    public Cluster(Catalog catalog, Item firstItem)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        if (firstItem == null)
            throw new ArgumentNullException(nameof(firstItem), "El ítem inicial no puede ser nulo.");
        if (firstItem.Catalog != _catalog)
            throw new ArgumentException("El ítem no pertenece al catálogo del clúster.");

        _members.Add(firstItem);
        CanonicalItem = firstItem;
    }

    public void AddItemCluster(Item item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item), "El ítem no puede ser nulo.");
        if (item.Catalog != _catalog)
            throw new ArgumentException("El ítem no pertenece al catálogo del clúster.");
        if (_members.Contains(item))
            throw new ArgumentException("El ítem ya está en el clúster.");

        _members.Add(item);
        RecalculateCanonical();
    }

    public void RecalculateCanonical()
    {
        CanonicalItem = _members
            .OrderByDescending(i => i.Description.Length)
            .ThenByDescending(i => i.Title.Length)
            .ThenBy(i => i.Id)
            .First();
    }
    
    public void MergeCluster(Cluster other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other), "El clúster a fusionar no puede ser nulo.");
        if (other._catalog != _catalog)
            throw new ArgumentException("Los clústeres deben pertenecer al mismo catálogo.");

        foreach (var item in other._members)
        {
            if (!_members.Contains(item))
                _members.Add(item);
        }

        RecalculateCanonical();
    }
    public void RemoveItemCluster(Item item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item), "El ítem no puede ser nulo.");
        if (!_members.Contains(item))
            throw new ArgumentException("El ítem no pertenece al clúster.");

        _members.Remove(item);

        if (item == CanonicalItem && _members.Count > 0)
            RecalculateCanonical();
        else if (_members.Count == 0)
            CanonicalItem = null;
    }
    
    public bool IsItemInCluster(Item item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item), "El ítem no puede ser nulo.");

        return _members.Contains(item);
    }



}