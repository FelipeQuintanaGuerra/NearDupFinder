using DTOs;

namespace Logging;

public class UserProvider
{
    private readonly LogUserDTO _user;

    public UserProvider(LogUserDTO user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null");
        }

        _user = user;
    }

    public LogUserDTO GetUser()
    {
        return _user; 
    }

}