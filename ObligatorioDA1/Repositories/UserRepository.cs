using Domain;

namespace Repositories;

public class UserRepository
{
    private static Dictionary<string, User> _users = new();

    public UserRepository()
    {
        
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
    
}
