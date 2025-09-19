using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Domain;

public class User
{
    public string Name { get;}
    public string Surname { get;}
    public string Mail { get;}
    public DateTime  BirthDate { get;}
    public string Password { get;}
    public User(string name, string surname, string mail, DateTime birthDate, string password)
    {
        //Validadores nombre
        if (name == "")
            throw new NullReferenceException("El nombre no puede estar vacío.");
        if (!name.All(char.IsLetter))
            throw new ArgumentException("El nombre solo puede contener letras.");
        
        //Validadores apellido
        if (surname == "")
            throw new NullReferenceException("El apellido no puede estar vacío.");
        if (!surname.All(char.IsLetter))
            throw new ArgumentException("El apellido solo puede contener letras.");

        //Validadores apellido

        if (!Regex.IsMatch(mail, @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.com$", RegexOptions.IgnoreCase))
            throw new ArgumentException("El mail tiene que ser del formato _@_.com.");
        
        //Validadores fecha de nacimiento
        if (birthDate > DateTime.Now)
            throw new ArgumentException("La fecha no puede ser posterior a la actual");
        var oldestDate = new DateTime(1900, 1, 1);
        if(birthDate < oldestDate)
            throw new ArgumentException("La fecha no puede ser menor al 1/1/1900.");

        //Validadores contrasena
        if(!IsValidPassword(password))
            throw new ArgumentException("La contraseña no cumple todos los requisitos");
        //REVISAR ESTO
        //FALTA PASARLA A HASH
            
        
        Name = name;
        Surname = surname;
        Mail = mail;
        BirthDate = birthDate;
        Password = HashPassword(password);
    }

    public bool IsValidPassword(string password)
    {
        bool isValid = false;
        if (password.Length < 8)
            throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");
        if (!password.Any(char.IsUpper))
            throw new ArgumentException("La contraseña debe tener al menos una mayúscula.");
        if (!password.Any(char.IsLower))
            throw new ArgumentException("La contraseña debe tener al menos una minuscula.");
        if (!password.Any(char.IsDigit))
            throw new ArgumentException("La contraseña debe contener al menos un número.");
        if (!password.Any(c => !char.IsLetterOrDigit(c)))
            throw new ArgumentException("La contraseña debe contener al menos un carácter especial.");
        isValid = true;
        return isValid;
    }
    private static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = sha.ComputeHash(bytes);
        return Convert.ToHexString(hashBytes); // .NET 5+ → devuelve string hex
    }
}