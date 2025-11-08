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

    public void Log(string action,string detail)
    {
        LogUserDTO userDTO = _userProvider.GetUser();
        string timestamp = DateTime.UtcNow.ToString("o");
        string role = GetStringRoles(userDTO);
        string entry = $"[{timestamp}] Usuario: {userDTO.Name} | Roles: {role} | Operacion: {action} | {detail}";
        _logs.Add(entry);
    }

    public static string GetStringRoles(LogUserDTO userDTO)
    {
        
        string result = "Ninguno";
            
        List<string> roles = new List<string>();

        if (userDTO.Role.HasFlag(UserRoles.Admin))
        {
            roles.Add("Administrador del Sistema");
        }

        if (userDTO.Role.HasFlag(UserRoles.Revisor))
        {
            roles.Add("Revisor de Catálogo");
        }

        if (userDTO.Role.HasFlag(UserRoles.Operario))
        {
            roles.Add("Operario");
        }

        if (roles.Count > 0)
        {
            result = string.Join(", ", roles);
        }

        return result;
    }

    public List<string> GetLogs()
    {
        return _logs;
    }
}