namespace Domain;

public class Item
{
    public string Name { get;}

    public Item(string name)
    {
        if (name == "")
            throw new ArgumentException("El nombre no puede estar vacío.");

        Name = name;
    }
}