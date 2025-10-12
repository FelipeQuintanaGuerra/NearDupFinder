using DTOs;

namespace Logging;

public class UserProvider
{
    public UserProvider(GetUserDTO user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null");
        }
    }
}