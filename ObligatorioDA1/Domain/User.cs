namespace Domain;

public class User
{
    public string Name { get;}
    public User(string name)
    {
        if (name == "")
            throw new ArgumentException("El nombre no puede estar vacío.");
        
        Name = name;
    }
}