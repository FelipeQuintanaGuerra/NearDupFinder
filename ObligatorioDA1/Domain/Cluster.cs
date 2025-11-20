namespace Domain
{
    public class Cluster
    {
        public int Id { get; private set; }
        public Item CanonicalItem { get; private set; }
        public List<Item> Members { get; private set; }
        
        public string? CanonicalImageBase64 { get; private set; }
        
        public decimal? CanonicalPrice { get; private set; }
        
        public int? MinStockThreshold { get; private set; }
        public int CanonicalStock => Members.Sum(m => m.Stock);
        public User? Creator {get; set;}
        
        public Catalog Catalog { get; set; }

        private Cluster()
        {
        }

        public Cluster(List<Item> items)
        {
            if (items == null || items.Count == 0)
                throw new ArgumentException("La lista de ítems no puede ser nula ni vacía.");
            
            Members = new List<Item>(items);

            CanonicalItem = SelectCanonicalItem();
            Catalog = Members[0].Catalog;
        }

        private Item SelectCanonicalItem()
        {
            return Members
                .OrderByDescending(i => i.Description.Length)
                .ThenByDescending(i => i.Title.Length)
                .First();
        }
        public void ConfigureCanonical(string? imageBase64OrNull, decimal price, int minStockThreshold, User creator)
        {   
            if (price <= 0) throw new ArgumentException(nameof(price));
            if (minStockThreshold < 0) throw new ArgumentException(nameof(minStockThreshold));

            CanonicalImageBase64 = imageBase64OrNull;
            CanonicalPrice = price;
            MinStockThreshold = minStockThreshold;
            Creator = creator;
        }
    }
}