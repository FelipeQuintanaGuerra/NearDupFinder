namespace Domain;

public class Cluster
{
    private readonly List<Item> _members = new();

    public int Id { get; set; }
    public Item CanonicalItem { get; private set; }
    public IReadOnlyCollection<Item> Members => _members.AsReadOnly();

    public Cluster(IEnumerable<Item> items)
    {
        if (items == null || !items.Any())
            throw new ArgumentException("El clúster debe tener al menos un ítem.");

        _members.AddRange(items);
        CanonicalItem = SelectCanonicalItem(_members);
    }

    private Item SelectCanonicalItem(IEnumerable<Item> items)
    {
        return items
            .OrderByDescending(i => i.Description.Length)
            .ThenByDescending(i => i.Title.Length)
            .ThenBy(i => i.Id)
            .First();
    }
}