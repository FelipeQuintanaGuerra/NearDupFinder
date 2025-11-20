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
        _context.Duplicates.RemoveRange(_context.Duplicates);_context.SaveChanges();
    }
    public List<Duplicate> GetAll()
    {
        return _context.Duplicates.ToList();
    }
}