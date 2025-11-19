using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Utils;

namespace Domain;

public class User
{
    public string Name { get; set; }
    public string Surname { get; set; }
    [Key]
    public string Mail { get; set; }
    public DateTime  BirthDate { get; set;}
    public string Password { get; set;}
    public string Salt { get;  set; }
    public UserRoles Role { get; set;} = UserRoles.Admin;
    public bool IsAdmin { get; set; }
    public bool IsReviewer { get; set; }
    public bool IsOperator { get; set; }
    public List<Notification> Notifications = new();
  
    public User() { } //Constructor para que ejecute EF, sino sobreescribe el Salt.

    public User(string name, string surname, string mail, DateTime birthDate, string password,UserRoles role)
    {
        ValidateName(name);
        ValidateSurname(surname);
        ValidateMail(mail);
        ValidateDate(birthDate);
        ValidatePassword(password);
        
        string salt = GenerateSalt();    
        Name = name;
        Surname = surname;
        Mail = mail;
        BirthDate = birthDate;
        Salt = salt;
        Password = HashPassword(password, salt);
        Role = role;
        IsAdmin = role.HasFlag(UserRoles.Admin) || role == 0;
        IsReviewer = role.HasFlag(UserRoles.Revisor);
        IsOperator = role.HasFlag(UserRoles.Operario);
    }

    public void AddNotification(Notification notification)
    {
        Notifications.Add(notification);
    }

    public List<Notification> GetUserNotifications()
    {
        {
            return Notifications
                .Where(n => !n.IsRead)
                .ToList();
        }
    }

    public static void ValidatePassword(string password)
    {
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
    }

    private static void ValidateDate(DateTime birthDate)
    {
        if (birthDate > DateTime.Now)
            throw new ArgumentException("La fecha no puede ser posterior a la actual");
        var oldestDate = new DateTime(1900, 1, 1);
        if(birthDate < oldestDate)
            throw new ArgumentException("La fecha no puede ser menor al 1/1/1900.");
    }

    private static void ValidateMail(string mail)
    {
        if (!Regex.IsMatch(mail, @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.com$", RegexOptions.IgnoreCase))
            throw new ArgumentException("El mail tiene que ser del formato _@_.com.");
    }

    private void ValidateSurname(string surname)
    {
        if (IsEmpty(surname))
            throw new ArgumentException("El apellido no puede estar vacío.");
        if (!IsLetterOnly(surname))
            throw new ArgumentException("El apellido solo puede contener letras.");
    }
    private void ValidateName(string name)
    {
        if (IsEmpty(name))
            throw new ArgumentException("El nombre no puede estar vacío.");
        if (!IsLetterOnly(name))
            throw new ArgumentException("El nombre solo puede contener letras.");
    }

    public bool IsEmpty(string String)
    {
        return string.IsNullOrWhiteSpace(String);
    }
    public bool IsLetterOnly(string String)
    {
        return String.All(char.IsLetter);
    }
    
    public string BirthDateToString(DateTime date)
    {
        return date.ToString("M-d-yyyy");
    }
    
    public static string HashPassword(string password, string salt)
    {
        var saltBytes = Convert.FromBase64String(salt);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 100_000, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32);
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