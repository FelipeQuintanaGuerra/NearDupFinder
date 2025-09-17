namespace Domain;

public class User
{
    public string Name { get;}
    public string Surname { get;}
    public User(string name, string surname)
    {
        if (name == "")
            throw new ArgumentException("El nombre no puede estar vacío.");
        
        if (!name.All(char.IsLetter))
            throw new ArgumentException("El nombre solo puede contener letras.");
        
        if (surname == "")
            throw new ArgumentException("El apellido no puede estar vacío.");
        
        Name = name;
        Surname = surname;
    }
}