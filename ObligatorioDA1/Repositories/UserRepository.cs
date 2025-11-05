using System.Text.RegularExpressions;
using Domain;
using Utils;

namespace Repositories;

public class UserRepository
{
    private static Dictionary<string, User> _users = new();

    public UserRepository()
    {
        if (!_users.ContainsKey("admin@mail.com"))
        {
            var defaultUser = new User(
                "Admin",
                "User",
                "admin@mail.com",
                new DateTime(2000, 1, 1),
                SystemConstants.SystemDefaultPassword,
                UserRoles.Admin | UserRoles.Revisor | UserRoles.Operator
            );

            _users.Add(defaultUser.Mail, defaultUser);
        }
    }

    public List<User> GetAll()
    {
        return _users.Values.ToList();
    }

    public void Add(User user)
    {
        ValidateMail(user.Mail);
        if(GetUserByMail(user.Mail) != null)
            throw new ArgumentException($"Ya existe un usuario con ese mail.");
        _users.Add(user.Mail, user);
    }
    
    public User? GetUserByMail(string mail)
    {
        _users.TryGetValue(mail, out var user);
        return user;
    }
    public void Clear()
    {
        _users.Clear();
    }
    
    public void DeleteUserByMail(string mail)
    {
        if (!_users.TryGetValue(mail, out var userToDelete))
            throw new KeyNotFoundException($"No se encontró un usuario con ese mail.");

        if (userToDelete.IsAdmin)
        {
            bool hasOtherAdmins = _users.Values.Any(u => u.IsAdmin && u.Mail != mail);

            if (!hasOtherAdmins)
                throw new InvalidOperationException("No se puede eliminar el último admin del sistema.");
        }
        _users.Remove(mail);
    }
    private static void ValidateMail(string mail)
    {
        if (!Regex.IsMatch(mail, @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.com$", RegexOptions.IgnoreCase))
            throw new ArgumentException("El mail tiene que ser del formato _@_.com.");
    }
}
