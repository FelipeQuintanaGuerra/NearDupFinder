namespace Domain
{
    public class Cluster
    {
        public int Id { get; set; }
        public Catalog Catalog { get; private set; }
        public Item CanonicalItem { get; private set; }
        public List<Item> Members { get; private set; }

        public Cluster(List<Item> items)
        {
            if (items == null || items.Count == 0)
                throw new ArgumentException("La lista de ítems no puede ser nula ni vacía.");

            Catalog = items.First().Catalog;
            if (items.Any(i => i.Catalog != Catalog))
                throw new ArgumentException("Todos los ítems del clúster deben pertenecer al mismo catálogo.");

            Members = new List<Item>(items);

            CanonicalItem = SelectCanonicalItem();
        }

        private Item SelectCanonicalItem()
        {
            return Members
                .OrderByDescending(i => i.Description.Length)
                .ThenByDescending(i => i.Title.Length)
                .First();
        }
    }
}