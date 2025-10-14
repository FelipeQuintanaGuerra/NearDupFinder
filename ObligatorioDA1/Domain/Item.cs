namespace Domain;

public class Item
{
    private static int _counter = 0;
    
    public string Title { get; private set; }
    public string Brand { get; private set; }
    public string Model { get; private set; }
    public string Description { get; private set; }
    public string Category { get; private set; }
    public Catalog Catalog { get; private set; }
    public int int { get; }

    public Item(string title, string brand, string model, string description, string category, Catalog catalog)
    {
        ValidateTitle(title);
        ValidateBrand(brand);
        ValidateModel(model);
        ValidateDescription(description);
        ValidateCategory(category);
        ValidateCatalog(catalog);

        _counter++;

        Id = _counter;
        Title = title;
        Brand = brand;
        Model = model;
        Description = description;
        Category = category;
        Catalog = catalog;
    }
    
    public Item(int id, string title, string brand, string model, string description, string category, Catalog catalog) // Constructor usado para tests o carga manual

    {
        ValidateTitle(title);
        ValidateBrand(brand);
        ValidateModel(model);
        ValidateDescription(description);
        ValidateCategory(category);
        ValidateCatalog(catalog);

        Id = id;
        Title = title;
        Brand = brand;
        Model = model;
        Description = description;
        Category = category;
        Catalog = catalog;
    }


    private static void ValidateCatalog(Catalog catalog)
    {
        if (catalog == null)
            throw new ArgumentNullException("El item debe tener un catalogo asignado");
    }

    private static void ValidateCategory(string category)
    {
        if (category.Length > 40)
            throw new ArgumentException("La categoria es mas larga de lo permitido (40)");
    }

    private static void ValidateDescription(string description)
    {
        if (description == "")
            throw new NullReferenceException("La descripcion no puede estar vacía.");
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
        if (title == "")
            throw new NullReferenceException("El titulo no puede estar vacío.");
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
        ValidateCatalog(updated.Catalog);
        
        Title = updated.Title;
        Brand = updated.Brand;
        Model = updated.Model;
        Description = updated.Description;
        Category = updated.Category;
        Catalog = updated.Catalog;
    }
}