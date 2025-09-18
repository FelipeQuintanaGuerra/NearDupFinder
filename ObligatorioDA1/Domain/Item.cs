namespace Domain;

public class Item
{
    private static int _counter = 0;
    
    public string Title { get;}
    public string Brand { get;}
    public string Model { get;}
    public string Description { get;}
    public string Category { get;}
    public Catalog Catalog { get; }
    public int Id { get; }

    public Item(string title, string brand, string model, string description, string category, Catalog catalog)
    {
        //Validadores titulo
        if (title == "")
            throw new NullReferenceException("El titulo no puede estar vacío.");
        if (title.Length > 120)
            throw new ArgumentException("El titulo es mas largo de lo permitido (120)");
        
        //Validaciones marca
        if (brand.Length > 60)
            throw new ArgumentException("La marca es mas larga de lo permitido (60)");
        
        //Validadores modelo
        if (model.Length > 60)
            throw new ArgumentException("El modelo es mas largo de lo permitido (60)");
       
        //Validadores descripcion
        if (description == "")
            throw new NullReferenceException("La descripcion no puede estar vacía.");
        if (description.Length > 400)
            throw new ArgumentException("La marca es mas larga de lo permitido (400)");

        //Validadores categoria
        if (category.Length > 40)
            throw new ArgumentException("La categoria es mas larga de lo permitido (40)");

        if (catalog == null)
            throw new ArgumentNullException("El item debe tener un catalogo asignado");

        _counter++;
        Id = _counter;
        
        Title = title;
        Brand = brand;
        Model = model;
        Description = description;
        Category = category;
        Catalog = catalog;
    }
}