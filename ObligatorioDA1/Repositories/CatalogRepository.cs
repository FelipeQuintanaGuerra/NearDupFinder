using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repositories;
public class CatalogRepository
{
    private SqlContext _context;

    public CatalogRepository(SqlContext context)
    {
        _context = context;
    }
    
    public List<Catalog> GetAll()
    {
        return _context.Catalogs
            .Include(c => c.Items)
            .Include(c => c.Duplicates)
            .ThenInclude(d => d.Item1)
            .Include(c => c.Duplicates)
            .ThenInclude(d => d.Item2)
            .ToList();
    }

    private bool ValidateCatalog(Catalog catalog)
    {
        if (catalog == null)
        {
            throw new ArgumentNullException(nameof(catalog),"El catalogo no puedo ser nulo");
        }
        else
        {
            if (!_context.Catalogs.Any(c => c.Title == catalog.Title)) {
                return true;
            } else {
                throw new ArgumentException(nameof(catalog),"El catalogo ya existe");
            }
        }
    }

    public void Add(Catalog catalog)
    {
        if (ValidateCatalog(catalog))
        {
            _context.Catalogs.Add(catalog);
            _context.SaveChanges();
        }
    }
    
    public Catalog GetCatalogByTitle(string title)
    {
        return _context.Catalogs
            .Include(c => c.Duplicates)
                .ThenInclude(d => d.Item1)
                    .ThenInclude(i => i.Catalog)
            .Include(c => c.Duplicates)
                .ThenInclude(d => d.Item2)
                    .ThenInclude(i => i.Catalog)
            .Include(c => c.Items)
            .FirstOrDefault(c => c.Title == title);
    }
    public bool Exists(string title)
    {
        return _context.Catalogs.AsNoTracking().Any(x => x.Title == title);
    }
    
    public void DeleteCatalogByTitle(string title)
    { 
        Catalog catalog = _context.Catalogs
            .Include(c => c.Items)
            .Include(c => c.Duplicates)
            .FirstOrDefault(c => c.Title == title);        if (catalog != null)
        {
            _context.Catalogs.Remove(catalog);
            _context.SaveChanges();
        }
    }

    public void Clear()
    {
        _context.Catalogs.RemoveRange(_context.Catalogs);
        _context.SaveChanges();
    }
    
    public void Update(Catalog catalog, string newTitle, string newDescription)
    {
        catalog.Update(newTitle, newDescription);
        _context.SaveChanges();
    }
    
    public void Save()
    {
        _context.SaveChanges();
    }
}