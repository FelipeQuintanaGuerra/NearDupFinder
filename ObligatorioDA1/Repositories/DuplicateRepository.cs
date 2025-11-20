using Domain;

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
        return _context.Duplicates.ToList();
    }
    public void Add(Duplicate duplicate)
    {
        _context.Duplicates.Add(duplicate); 
        Save();
    }
    public void Save()
    {
        _context.SaveChanges();
    }
}