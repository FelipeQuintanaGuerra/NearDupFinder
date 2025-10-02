using Domain;

namespace Repositories;

public class CatalogRepository
{
    private readonly List<Catalog> _catalogs = new List<Catalog>();
    
    public List<Catalog> GetAll()
    {
        return _catalogs.ToList();
    }

    public void Add(Catalog catalog)
    {
        if (catalog == null)
        {
            throw new ArgumentNullException(nameof(catalog),"Catalog must not be null");
        }
        else
        {
            if (!_catalogs.Contains(catalog))
            {
                _catalogs.Add(catalog);
            }
            else
            {
                throw new ArgumentException(nameof(catalog),"Catalog already exists");
            }
        }
    }
    
    public Catalog GetCatalogByTitle(string title)
    {
        return _catalogs.FirstOrDefault(c => c.Title == title);
    }
    
    public void DeleteCatalogByTitle(string title)
    { 
        int catalogIndex = _catalogs.FindIndex(c => c.Title == title);
        if (catalogIndex != -1)
        {
            _catalogs.RemoveAt(catalogIndex);
        }
    }
}