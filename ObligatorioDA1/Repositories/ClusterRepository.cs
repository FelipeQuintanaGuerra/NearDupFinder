using Domain;

namespace Repositories;

public class ClusterRepository
{
    private SqlContext _context;

    public ClusterRepository(SqlContext context)
    {
        _context = context;
    }
    public void Clear()
    {
        _context.Clusters.RemoveRange(_context.Clusters);
        Save();
    }
    public List<Cluster> GetAll()
    {
        return _context.Clusters.ToList();
    }
    public void Add(Cluster cluster)
    {
        if (cluster == null)
            throw new ArgumentNullException(nameof(cluster));

        _context.Clusters.Add(cluster);
        Save();
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}