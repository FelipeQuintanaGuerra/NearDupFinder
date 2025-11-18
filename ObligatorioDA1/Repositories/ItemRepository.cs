    using Microsoft.EntityFrameworkCore;

    namespace Repositories;
    using Domain;


    public class ItemRepository
    {
        private SqlContext _context;

        public ItemRepository(SqlContext context)
        {
            _context = context;
        }
        public void Clear()
        {
            _context.Items.RemoveRange(_context.Items);
            _context.SaveChanges();
        }
        public void Add(Item item)
        {
        _context.Items.Add(item);
        _context.SaveChanges();
        }

        public List<Item> GetAll()
        {
            return _context.Items
                .Include(i => i.Catalog)
                .ToList();
        }

        public Item? GetById(string id)
        {
            return _context.Items
                .Include(i => i.Catalog)
                .FirstOrDefault(x => x.Id == id);
        }
        public void RemoveById(string id)
        {
            var item = _context.Items.FirstOrDefault(x => x.Id == id);
            if (item == null)
                throw new ArgumentException("El item no existe");

            _context.Items.Remove(item);
            _context.SaveChanges();
        }

        public bool Exists(string id)
        {
            return _context.Items.Any(x => x.Id == id);
        }
        public List<Item> GetItemsByCatalogTitle(string catalogTitle)
        {
            return _context.Items
                .Include(i => i.Catalog)
                .Where(x => x.Catalog.Title == catalogTitle)
                .ToList();
        }

        public void Update(Item updatedItem)
        {
            if (updatedItem == null)
                throw new ArgumentNullException(nameof(updatedItem), "El ítem actualizado no puede ser nulo.");

            var existingItem = _context.Items
                .Include(i => i.Catalog)
                .FirstOrDefault(x => x.Id == updatedItem.Id);

            if (existingItem == null)
                throw new ArgumentException("No existe un ítem con ese ID.");

            existingItem.UpdateWith(updatedItem);
            _context.SaveChanges();
        }
    }