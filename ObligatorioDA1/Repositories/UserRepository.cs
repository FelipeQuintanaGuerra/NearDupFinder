using System.Text.RegularExpressions;
using Domain;
using Microsoft.EntityFrameworkCore;
using Utils;

namespace Repositories;

public class UserRepository
{
    private SqlContext _context;

    public UserRepository(SqlContext context)
    {
        _context = context;

        if (_context.Users.FirstOrDefault(u => u.Mail.Equals("admin@mail.com")) == null)
        {
            var defaultUser = new User(
                "Admin",
                "User",
                "admin@mail.com",
                new DateTime(2000, 1, 1),
                SystemConstants.SystemDefaultPassword,
                UserRoles.Admin | UserRoles.Revisor | UserRoles.Operario
            );

            _context.Users.Add(defaultUser);
            Save();
        }
    }

    public List<User> GetAll()
    {
        return _context.Users.AsNoTracking().ToList();
    }

    public void Save()
    {
        _context.SaveChanges();
    }
    public void Add(User user)
    {
        ValidateMail(user.Mail);
        if(GetUserByMail(user.Mail) != null)
            throw new ArgumentException($"Ya existe un usuario con ese mail.");
        _context.Users.Add(user);
        Save();
    }
    
    public User? GetUserByMail(string mail)
    {
        return _context.Users.AsNoTracking().FirstOrDefault(u => u.Mail == mail);
    }
    
    public void DeleteUserByMail(string mail)
    {
        User? userToDelete = GetUserByMail(mail);
        if (userToDelete == null)
            throw new KeyNotFoundException($"No se encontró un usuario con ese mail.");

        if (userToDelete.IsAdmin)
        {
            bool hasOtherAdmins = _context.Users.Any(u => u.IsAdmin && u.Mail != mail);

            if (!hasOtherAdmins)
                throw new InvalidOperationException("No se puede eliminar el último admin del sistema.");
        }
        _context.Users.Remove(userToDelete);
        Save();
    }
    private static void ValidateMail(string mail)
    {
        if (!Regex.IsMatch(mail, @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.com$", RegexOptions.IgnoreCase))
            throw new ArgumentException("El mail tiene que ser del formato _@_.com.");
    }

    public void Clear()
    {
        _context.Users.RemoveRange(_context.Users);
        Save();
        
    }
}
