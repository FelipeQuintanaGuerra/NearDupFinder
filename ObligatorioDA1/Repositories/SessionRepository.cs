using DTOs;

namespace Repositories;

public class SessionRepository
{
    private static GetUserDTO? _currentUser = new();

    public SessionRepository()
    {
        _currentUser = null;
    }

    public GetUserDTO? GetCurrentSessionUser()
    {
        return _currentUser;
    }
    public void SetCurrentUser(GetUserDTO user)
    {
        _currentUser = user;
    }

    public void ClearCurrentUser()
    {
        _currentUser = null;
    }
}