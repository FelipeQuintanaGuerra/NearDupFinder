using Domain;
using DTOs;
using Repositories;

namespace Logging;

public class UserProvider
{
    private readonly SessionRepository _sessionRepository;
    
    public UserProvider(SessionRepository sessionRepository)
    {
        ValidateSessionRepository(sessionRepository);
        _sessionRepository = sessionRepository;
    }

    private static void ValidateSessionRepository(SessionRepository sessionRepository)
    {
        if (sessionRepository == null)
        {
            throw new ArgumentNullException(nameof(sessionRepository), "Session repository cannot be null");
        }
    }

    public LogUserDTO GetUser()
    {
        GetUserDTO userDTO = _sessionRepository.GetCurrentSessionUser();

        if (userDTO == null)
        {
            return new LogUserDTO()
            {
                Name = "Usuario no logueado",
                Role = (UserRoles.Admin | UserRoles.Revisor),
            };
        }

        UserRoles role = 0;
        if (userDTO.IsAdmin)
        {
            role = role | UserRoles.Admin;
        }
        if (userDTO.IsReviewer)
        {
            role = role | UserRoles.Revisor;
        }
        if (userDTO.IsOperator)
        {
            role = role | UserRoles.Operario;
        }
        LogUserDTO user = new LogUserDTO()
        {
            Name = userDTO.Name,
            Role = role
        };
        
        return user; 
    }

}