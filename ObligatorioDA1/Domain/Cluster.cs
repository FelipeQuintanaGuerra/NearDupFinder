namespace Domain;

public class Cluster
{
    public Catalog Catalog { get; }
    public Item CanonicalItem { get; private set; }

    private readonly List<Item> _members = new();
    public IReadOnlyCollection<Item> Members => _members.AsReadOnly();

    public Cluster(Catalog catalog, Item firstItem)
    {
        Catalog = catalog;
        CanonicalItem = firstItem;
        _members.Add(firstItem);
    }
}