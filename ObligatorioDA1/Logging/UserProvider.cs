using DTOs;

namespace Logging;

public class UserProvider
{
    private readonly GetUserDTO _user;

    public UserProvider(GetUserDTO user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null");
        }

        _user = user;
    }

    public GetUserDTO GetUser()
    {
        return _user; 
    }

}