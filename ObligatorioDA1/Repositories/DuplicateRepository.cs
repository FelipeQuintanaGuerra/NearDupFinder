using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repositories;

public class DuplicateRepository
{
    private SqlContext _context;

    public DuplicateRepository(SqlContext context)
    {
        _context = context;
    }
    public void Clear()
    {
        _context.Duplicates.RemoveRange(_context.Duplicates);
        Save();
    }
    public List<Duplicate> GetAll()
    {
        return _context.Duplicates
            .Include(d => d.Item1).ThenInclude(i => i.Catalog)
            .Include(d => d.Item2).ThenInclude(i => i.Catalog)
            .Include(d => d.Catalog)
            .ToList();
    }
    public void Add(Duplicate duplicate)
    {
        if (duplicate == null)
            throw new ArgumentNullException(nameof(duplicate));

        _context.Duplicates.Add(duplicate);
        _context.SaveChanges();
    }

    public void Save()
    {
        _context.SaveChanges();
    }

    public void Remove(Duplicate duplicate)
    {
        if (duplicate == null)
            throw new ArgumentException("El item no existe");
            
        _context.Duplicates.Remove(duplicate);
        Save();
    }
}