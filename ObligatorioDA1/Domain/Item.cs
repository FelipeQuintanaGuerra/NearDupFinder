namespace Domain;

public class Item
{
    public string Title { get;}

    public Item(string title)
    {
        if (title == "")
            throw new ArgumentException("El titulo no puede estar vacío.");

        Title = title;
    }
}