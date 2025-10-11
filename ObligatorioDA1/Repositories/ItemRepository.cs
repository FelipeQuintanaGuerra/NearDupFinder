    namespace Repositories;
    using Domain;


    public class ItemRepository
    {
        private static List<Item> _items = new();
        public void Clear()
        {
            _items.Clear();
        }
        public void Add(Item item)
        {
            _items.Add(item);
        }

        public List<Item> GetAll()
        {
            return _items;
        }

        public Item? GetById(int id)
        {
           return _items.Find(x => x.Id == id);
        }
        public void RemoveById(int id)
        {
            var item = GetById(id);
            if (item == null)
                throw new ArgumentException("El item no existe");
            
            _items.Remove(item);
        }

        public bool Exists(int id)
        {
            return _items.Any(x => x.Id == id);
        }
        public List<Item> GetItemsByCatalogTitle(string catalogTitle)
        {
            return _items.Where(x => x.Catalog.Title == catalogTitle).ToList();
        }

        public void Update(Item updatedItem)
        {
            if (updatedItem == null)
                throw new ArgumentNullException(nameof(updatedItem), "El ítem actualizado no puede ser nulo.");
            var existingItem = GetById(updatedItem.Id);
            if (existingItem == null)
                throw new ArgumentException("No existe un ítem con ese ID.");
            
            existingItem.UpdateWith(updatedItem);

        }
    }