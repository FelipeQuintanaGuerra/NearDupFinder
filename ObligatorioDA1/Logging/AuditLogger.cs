using Domain;
using DTOs;

namespace Logging;

public class AuditLogger
{
    private readonly UserProvider _userProvider;
    private readonly List<string> _logs = new List<string>();
    
    public AuditLogger(UserProvider userProvider)
    {
        if (userProvider == null)
        {
            throw new ArgumentNullException(nameof(userProvider),"User provider must not be null");
        }
        _userProvider = userProvider;
    }

    public void Log(string action,string affectedEntity)
    {
        GetUserDTO userDTO = _userProvider.GetUser();
        string timestamp = DateTime.UtcNow.ToString("o");
        string role = GetStringRoles(userDTO);
        string entry = $"[{timestamp}] Usuario: {userDTO.Name} | Roles: {role} | Operacion: {action} | {affectedEntity}";
        _logs.Add(entry);
    }

    public static string GetStringRoles(GetUserDTO userDTO)
    {
        string roles = "Ninguno";
        if (userDTO.IsReviewer && userDTO.IsAdmin)
        {
            roles = "Administrador del Sistema y Revisor de Catálogo";
        }
        else
        {
            if (userDTO.IsAdmin)
            {
                roles = "Administrador del Sistema";
            }
            else
            {
                roles = "Revisor de Catálogo";
            }
        }

        return roles;
    }

    public List<string> GetLogs()
    {
        return _logs;
    }
}