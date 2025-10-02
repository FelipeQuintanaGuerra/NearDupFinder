using Domain;

namespace Repositories;

public class CatalogRepository
{
    private readonly List<Catalog> _catalogs = new List<Catalog>();
    
    public List<Catalog> GetAll()
    {
        return _catalogs;
    }

    public void Add(Catalog catalog)
    {
        _catalogs.Add(catalog);
    }
}