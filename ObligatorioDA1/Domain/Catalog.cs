namespace Domain;

public class Catalog
{
    public string Title { get;}
    public string Description { get;}

    public Catalog(string title, string description)
    {
        //Validadores titulo
        if (title == "")
            throw new NullReferenceException("El titulo no puede estar vacío.");
        if (title.Length > 120)
            throw new ArgumentException("El titulo es mas largo de lo permitido (120)");

        //Validadores descripcion
        if (description == "")
            throw new NullReferenceException("La descripcion no puede estar vacía.");
        if (description.Length > 400)
            throw new ArgumentException("La marca es mas larga de lo permitido (400)");

        
        Title = title;
        Description = description;
    }
}