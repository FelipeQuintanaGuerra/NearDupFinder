namespace Domain;

public class Catalog
{
    public string Title { get;}

    public Catalog(string title)
    {
        //Validadores titulo
        if (title == "")
            throw new ArgumentException("El titulo no puede estar vacío.");

        Title = title;
    }
}