using Domain;

namespace Repositories
{
    public class ClusterRepository
    {
        private readonly List<Cluster> _clusters = new();

        public void Add(Cluster cluster)
        {
            if (cluster == null)
                throw new ArgumentNullException(nameof(cluster), "El clúster no puede ser nulo.");

            if (_clusters.Contains(cluster))
                throw new ArgumentException("El clúster ya está registrado.");

            _clusters.Add(cluster);
        }
        public List<Cluster> GetAll()
        {
            return _clusters.ToList();
        }
        public Cluster? GetById(Item canonicalItem)
        {
            return _clusters.FirstOrDefault(c => c.CanonicalItem == canonicalItem);
        }
        public void Clear()
        {
            _clusters.Clear();
        }
        public bool Exists(Item CanonicalItem)
        {
            return _clusters.Any(c => c.CanonicalItem == CanonicalItem);
        }
        
    }
}