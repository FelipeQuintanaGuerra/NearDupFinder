    using Domain;
    using Microsoft.EntityFrameworkCore;

    namespace Repositories;


    public class ItemRepository
    {
        private SqlContext _context;

        public ItemRepository(SqlContext context)
        {
            _context = context;
        }
        public void Add(Item item)
        {
            _context.Items.Add(item);
            Save();
        }

        public List<Item> GetAll()
        {
            return _context.Items.AsNoTracking().Include(i => i.Catalog).ToList();
        }

        public Item? GetById(string id)
        {
            return _context.Items
                .Include(i => i.Catalog)
                .FirstOrDefault(i => i.Id == id);
        }
        public void RemoveById(string id)
        {
            var item = _context.Items
                .FirstOrDefault(i => i.Id == id);

            if (item == null)
                throw new ArgumentException("El ítem no existe");

            
            _context.Items.Remove(item);

            Save();
        }

        public bool Exists(string id)
        {
            return _context.Items.AsNoTracking().Any(x => x.Id == id);
        }
        public List<Item> GetItemsByCatalogTitle(string catalogTitle)
        {
            return _context.Items.AsNoTracking().Where(x => x.Catalog.Title == catalogTitle).ToList();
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
        public void Save()
        {
            _context.SaveChanges();
        }
        public void Clear()
        {
            _context.Catalogs.RemoveRange(_context.Catalogs);
            _context.SaveChanges();
        }
    }