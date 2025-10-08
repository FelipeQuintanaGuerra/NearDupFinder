using Domain;

namespace Repositories;

public class UserRepository
{
    private static Dictionary<string, User> _users = new();

    public UserRepository()
    {
     //checkear que siempre haya un admin en el sistema
     //sino agregar un admin default
    }

    public List<User> GetAll()
    {
        return _users.Values.ToList();
    }

    public void Add(User user)
    {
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
        bool removed = _users.Remove(mail);
        if (!removed)
            throw new KeyNotFoundException($"No se encontró un usuario con el mail '{mail}'.");

    }
    
}
