namespace Domain;

public class Item
{
    public string Title { get;}

    public Item(string title)
    {
        //Validadores titulo
        if (title == "")
            throw new ArgumentException("El titulo no puede estar vacío.");
        if (title.Length > 120)
            throw new ArgumentException("El titulo es mas largo de lo permitido (120");
        
        
        Title = title;
    }
}