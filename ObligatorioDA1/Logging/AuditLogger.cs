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
        string roles = "Ninguno";
        if (userDTO.Role.HasFlag(UserRoles.Admin | UserRoles.Revisor | UserRoles.Operator))
        {
            roles = "Administrador del Sistema, Revisor de Catálogo y Operario";
        }
        else
        {
            if (userDTO.Role == (UserRoles.Admin | UserRoles.Revisor))
            {
                roles = "Administrador del Sistema y Revisor de Catálogo";
            }
            else
            {
                if (userDTO.Role.HasFlag(UserRoles.Admin | UserRoles.Operator))
                {
                    roles = "Administrador del Sistema y Operario";
                }
                else
                {
                    if (userDTO.Role.HasFlag(UserRoles.Revisor | UserRoles.Operator))
                    {
                        roles = "Revisor de Catálogo y Operario";
                    }
                    else
                    {

                        if (userDTO.Role == UserRoles.Admin)
                        {
                            roles = "Administrador del Sistema";
                        }
                        else
                        {
                            if (userDTO.Role == UserRoles.Operator)
                            {
                                roles = "Operario";
                            }
                            else
                            {

                                roles = "Revisor de Catálogo";
                            }
                        }
                    }
                }
            }
        }

        return roles;
    }

    public List<string> GetLogs()
    {
        return _logs;
    }
}