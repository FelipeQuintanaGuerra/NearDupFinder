namespace Domain;

public class Item
{
    public string Title { get;}
    public string Brand { get;}

    public Item(string title, string brand)
    {
        //Validadores titulo
        if (title == "")
            throw new ArgumentException("El titulo no puede estar vacío.");
        if (title.Length > 120)
            throw new ArgumentException("El titulo es mas largo de lo permitido (120)");
        
        //Validaciones marca
        if (brand.Length > 60)
            throw new ArgumentException("La marca es mas larga de lo permitido (60)");
        
        Title = title;
        Brand = brand;
    }
}