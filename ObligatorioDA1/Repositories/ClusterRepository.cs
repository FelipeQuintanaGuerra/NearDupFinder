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
        public Cluster? GetById(int id)
        {
            return _clusters.FirstOrDefault(c => c.Id == id);
        }
        public void Clear()
        {
            _clusters.Clear();
        }
        public bool Exists(int id)
        {
            return _clusters.Any(c => c.Id == id);
        }
        
    }
}