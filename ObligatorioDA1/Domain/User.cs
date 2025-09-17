namespace Domain;

public class User
{
    public string Name { get;}
    public string Surname { get;}
    public User(string name, string surname)
    {
        //Validadores nombre
        if (name == "")
            throw new ArgumentException("El nombre no puede estar vacío.");
        if (!name.All(char.IsLetter))
            throw new ArgumentException("El nombre solo puede contener letras.");
        
        //Validadores apellido
        if (surname == "")
            throw new ArgumentException("El apellido no puede estar vacío.");
        if (!surname.All(char.IsLetter))
            throw new ArgumentException("El apellido solo puede contener letras.");
        
        Name = name;
        Surname = surname;
    }
}