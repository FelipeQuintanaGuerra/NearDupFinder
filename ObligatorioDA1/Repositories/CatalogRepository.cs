using Domain;

namespace Repositories;

public class CatalogRepository
{
    private readonly List<Catalog> _catalogs = new List<Catalog>();

    public List<Catalog> GetAll()
    {
        return _catalogs.ToList();
    }

    private bool ValidateCatalog(Catalog catalog)
    {
        if (catalog == null)
        {
            throw new ArgumentNullException(nameof(catalog), "Catalog must not be null");
        }
        else
        {
            if (!_catalogs.Contains(catalog))
            {
                return true;
            }
            else
            {
                throw new ArgumentException(nameof(catalog), "Catalog already exists");
            }
        }
    }

    public void Add(Catalog catalog)
    {
        if (ValidateCatalog(catalog))
        {
            _catalogs.Add(catalog);
        }
    }

    public Catalog GetCatalogByTitle(string title)
    {
        return _catalogs.FirstOrDefault(c => c.Title == title);
    }

    public void DeleteCatalogByTitle(string title)
    {
        int catalogIndex = _catalogs.FindIndex(c => c.Title == title);
        const int _notFoundNumber = -1;
        if (catalogIndex != _notFoundNumber)
        {
            _catalogs.RemoveAt(catalogIndex);
        }
    }
    public bool ExistsByTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("El título no puede estar vacío.");

        return _catalogs.Any(c => c.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
    }
    
    public int CountCatalogs()
    {
        return _catalogs.Count;
    }
    public void UpdateCatalog(Catalog updatedCatalog)
    {
        if (updatedCatalog == null)
            throw new ArgumentNullException(nameof(updatedCatalog), "El catálogo no puede ser nulo.");

        var existingCatalog = _catalogs.FirstOrDefault(c => c.Title == updatedCatalog.Title);

        if (existingCatalog == null)
            throw new ArgumentException("El catálogo no existe.");

        existingCatalog.Update(updatedCatalog.Title, updatedCatalog.Description);
    }


}