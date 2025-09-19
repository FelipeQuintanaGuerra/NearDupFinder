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
    public string Salt { get; }
    public User(string name, string surname, string mail, DateTime birthDate, string password)
    {
        //Validadores nombre
        if (IsEmpty(name))
            throw new NullReferenceException("El nombre no puede estar vacío.");
        if (!IsLetterOnly(name))
            throw new ArgumentException("El nombre solo puede contener letras.");
        
        //Validadores apellido
        if (IsEmpty(surname))
            throw new NullReferenceException("El apellido no puede estar vacío.");
        if (!IsLetterOnly(surname))
            throw new ArgumentException("El apellido solo puede contener letras.");

        //Validadores mail
        if (!IsValidMail(mail))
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
        string salt = GenerateSalt();    
        
        
        Name = name;
        Surname = surname;
        Mail = mail;
        BirthDate = birthDate;
        Salt = salt;
        Password = HashPassword(password, salt);
    }
    //Funciones auxiliares genericas
    public bool IsEmpty(string String)
    {
        return string.IsNullOrEmpty(String);
    }

    public bool IsLetterOnly(string String)
    {
        return String.All(char.IsLetter);
    }
    
    //Funciones auxiliares Mail
    public bool IsValidMail(string mail)
    {
        return Regex.IsMatch(mail, @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.com$", RegexOptions.IgnoreCase);
    }
    
    //Funciones auxiliares Password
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
    public static string HashPassword(string password, string salt)
    {
        var saltBytes = Convert.FromBase64String(salt);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 100_000, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32); // 256 bits
        return Convert.ToBase64String(hash);
    }
    private static string GenerateSalt()
    {
        var saltBytes = new byte[16];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(saltBytes);
        return Convert.ToBase64String(saltBytes);
    }
    public bool VerifyPassword(string password)
    {
        var hashToCheck = HashPassword(password, Salt);
        return hashToCheck == Password;
    }
}