using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Item
{
    private static int _counter = 0;
    [Key]
    public string Id { get; set; }
    public string Title { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public int Price { get; set; }
    public int Stock { get; set; }
    public Catalog Catalog { get; set; }
    public string? ImageBase64 { get; set; }
    public User Creator { get; set; }

    private Item()
    {
    }

    public Item(string id, string title, string brand, string model, string description, string category,int price,int stock,string? imagePath, Catalog catalog, User creator)
    {
            
        ValidateTitle(title);
        ValidateBrand(brand);
        ValidateModel(model);
        ValidateDescription(description);
        ValidateCategory(category);
        ValidatePrice(price);
        ValidateStock(stock);
        ValidateCatalog(catalog);

        if(string.IsNullOrEmpty(id))
        {
            while (catalog.Items.Any(item => item.Id == _counter.ToString()))
                _counter++;
            
            Id = _counter.ToString();
            _counter++;
        }
        else
        {
            while (catalog.Items.Any(item => item.Id == id)) 
            {
                id = _counter.ToString();
                _counter++; 
            }
            Id = id;
        }
        string? base64 = FromBase64OrPath(imagePath);
        


        Title = title;
        Brand = brand;
        Model = model;
        Description = description;
        Category = category;
        Price = price;
        Stock = stock;
        Catalog = catalog;
        ImageBase64 = base64;
        Creator = creator;
    }

    private static string? FromBase64OrPath(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (value.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
        {
            var comma = value.IndexOf(',');
            var raw = comma >= 0 ? value[(comma + 1)..] : value;
            _ = Convert.FromBase64String(raw);
            return raw;
        }

        try
        {
            _ = Convert.FromBase64String(value);
            return value;
        }
        catch
        {
            
        }

        if (!File.Exists(value))
            throw new ArgumentException(nameof(value), "La ruta proporcionada no es valida");

        byte[] imageBytes = File.ReadAllBytes(value);
        return Convert.ToBase64String(imageBytes);
    }

    private static void ValidateStock(int stock)
    {
        if (stock < 0)
        {
            throw new ArgumentException(nameof(stock),"El stock debe ser mayor o igual a 0");
        }
    }

    private static void ValidateCatalog(Catalog catalog)
    {
        if (catalog == null)
            throw new ArgumentNullException("El item debe tener un catalogo asignado");
    }
    
    private static void ValidatePrice(int price)
    {
        if (price <= 0)
        {
            throw new ArgumentException(nameof(price),"El precio debe ser mayor que cero");
        }
    }

    private static void ValidateCategory(string category)
    {
        if (category.Length > 40)
            throw new ArgumentException("La categoria es mas larga de lo permitido (40)");
    }

    private static void ValidateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("La descripcion no puede estar vacía.");
        if (description.Length > 400)
            throw new ArgumentException("La marca es mas larga de lo permitido (400)");
    }

    private static void ValidateModel(string model)
    {
        if (model.Length > 60)
            throw new ArgumentException("El modelo es mas largo de lo permitido (60)");
    }

    private static void ValidateBrand(string brand)
    {
        if (brand.Length > 60)
            throw new ArgumentException("La marca es mas larga de lo permitido (60)");
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("El titulo no puede estar vacío.");
        if (title.Length > 120)
            throw new ArgumentException("El titulo es mas largo de lo permitido (120)");
    }
    public void UpdateWith(Item updated)
    {
        if (updated == null)
            throw new ArgumentNullException(nameof(updated), "El item actualizado no puede ser nulo.");
        
        ValidateTitle(updated.Title);
        ValidateBrand(updated.Brand);
        ValidateModel(updated.Model);
        ValidateDescription(updated.Description);
        ValidateCategory(updated.Category);
        ValidatePrice(updated.Price);
        ValidateStock(updated.Stock);
        ValidateCatalog(updated.Catalog);
        
        Title = updated.Title;
        Brand = updated.Brand;
        Model = updated.Model;
        Description = updated.Description;
        Category = updated.Category;
        Price = updated.Price;
        Stock = updated.Stock;
        ImageBase64 = updated.ImageBase64;
        Catalog = updated.Catalog;
    }

    public void TakeStock(int amount, bool clustered)
    {
        bool notified = false;
        if (Stock <= 5)
            notified = true;
        if (amount > Stock)
            throw new ArgumentException("No se puede reservar mas que el stock del item");
        Stock -= amount;
        if ((Stock <= 5) && !notified && !clustered)
        {
            Notification notification =
                new Notification(Creator, "El stock del item" + Title + ", id: (" + Id + ") es menor que 5");
            Creator.AddNotification(notification);
        }
    }
    public void ReduceStock(int amount)
    {
        if (amount > Stock)
            throw new ArgumentException("No se puede reservar mas que el stock del item");

        Stock -= amount;
    }
}