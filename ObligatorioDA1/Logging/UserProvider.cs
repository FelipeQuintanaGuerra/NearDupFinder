using Domain;
using DTOs;
using Repositories;

namespace Logging;

public class UserProvider
{
    private readonly LogUserDTO _user;
    private readonly SessionRepository _sessionRepository;
    
    public UserProvider(SessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public LogUserDTO GetUser()
    {
        GetUserDTO userDTO = _sessionRepository.GetCurrentSessionUser();
        UserRoles role = UserRoles.Both;
        if (userDTO.IsReviewer && !userDTO.IsAdmin)
        {
            role = UserRoles.Revisor;
        }
        if (!userDTO.IsReviewer && userDTO.IsAdmin)
        {
            role = UserRoles.Admin;
        }
        LogUserDTO user = new LogUserDTO()
        {
            Name = userDTO.Name,
            Role = role
        };
        return user; 
    }

}