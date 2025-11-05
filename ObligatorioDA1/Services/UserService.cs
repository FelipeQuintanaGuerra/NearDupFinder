using Domain;
using DTOs;
using Logging;
using Repositories;
using Utils;

namespace Services;

public class UserService
{
    private readonly UserRepository _userRepository;
    private readonly SessionRepository _sessionRepository;
    private readonly AuditLogger _auditLogger;
    
    public UserService(UserRepository userRepository, SessionRepository sessionRepository,AuditLogger auditLogger)
    {
        ValidateUserRepository(userRepository);
        ValidateSessionRepository(sessionRepository);
        ValidateAuditLogger(auditLogger);
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
        _auditLogger = auditLogger;
    }

    private static void ValidateAuditLogger(AuditLogger auditLogger)
    {
        if (auditLogger == null)
        {
            throw new ArgumentNullException(nameof(auditLogger), "Audit logger is null");
        }
    }

    private static void ValidateSessionRepository(SessionRepository sessionRepository)
    {
        if (sessionRepository == null)
        {
            throw new ArgumentNullException(nameof(sessionRepository),"Session repository is null");
        }
    }

    private static void ValidateUserRepository(UserRepository userRepository)
    {
        if (userRepository == null)
        {
            throw new ArgumentNullException(nameof(userRepository),"User repository is null");
        }
    }

    public GetUserDTO Login(LoginDTO dto)
    {
        var user = _userRepository.GetUserByMail(dto.Mail);
        VerifyLogin(dto, user);

        var userDto = new GetUserDTO
        {
            Name = user.Name,
            Surname = user.Surname,
            Mail = user.Mail,
            BirthDate = user.BirthDate,
            Password = user.Password,
            IsAdmin = user.IsAdmin,
            IsReviewer = user.IsReviewer,
            IsOperator = user.IsOperator
        };
        _sessionRepository.SetCurrentUser(userDto);
        return userDto;
    }
    
    public GetUserDTO GetUserByMail(string mail)
    {
        var user = _userRepository.GetUserByMail(mail);
        UserNotNull(user); 
        return new GetUserDTO
        {
            Name = user.Name,
            Surname = user.Surname,
            Mail = user.Mail,
            BirthDate = user.BirthDate,
            IsAdmin = user.IsAdmin,
            IsReviewer = user.IsReviewer
        };
    }
    
    public List<GetUserDTO> GetAllUsers()
    {
        return _userRepository.GetAll()
            .Select(user => new GetUserDTO
            {
                Name = user.Name,
                Surname = user.Surname,
                Mail = user.Mail,
                IsAdmin = user.IsAdmin,
                IsReviewer = user.IsReviewer,
                BirthDate = user.BirthDate,
            }).ToList();
    }
    
    public UpdateUserDTO UpdateUser(UpdateUserDTO dto, string mail)
    {
        var user = _userRepository.GetUserByMail(mail);
        UserNotNull(user);
        
        ValidateName(dto.Name);
        ValidateSurname(dto.Surname);
        ValidateDate(dto.BirthDate);

        string _logDetail = GenerateUpdateLogDetail(user,dto);
        
        user.Name = dto.Name;
        user.Surname = dto.Surname;
        user.Mail = dto.Mail;
        user.BirthDate = dto.BirthDate;
        
        _auditLogger.Log("Actualizacion de usuario",_logDetail);

        return new UpdateUserDTO
        {
            Mail = user.Mail,
            Name = user.Name,
            Surname = user.Surname,
            BirthDate = user.BirthDate
        };
    }

    private string GenerateUpdateLogDetail(User user,UpdateUserDTO dto)
    {
        string result = "Usuario Editado: " + user.Mail;

        if (user.Name != dto.Name)
        {
            result = result + " | Nombre anterior: " + user.Name + " | Nuevo nombre: " + dto.Name;
        }

        if (user.Surname != dto.Surname)
        {
            result = result + " | Apellido anterior: " + user.Surname + " | Nuevo apellido: " + dto.Surname;
        }
        
        if (user.Mail != dto.Mail)
        {
            result = result + " | Mail anterior: " + user.Mail + " | Nuevo mail: " + dto.Mail;
        }
        
        if (user.BirthDate != dto.BirthDate)
        {
            result = result + " | Fecha de Nacimiento anterior: " + user.BirthDate.ToString("dd/MM/yyyy") + " | Nueva Fecha de Nacimiento: " + dto.BirthDate.ToString("dd/MM/yyyy");
        }

        return result;
    }

    public void CreateUser(CreateUserDTO dto)
    {
        var newUser = new User(
            dto.Name,
            dto.Surname,
            dto.Mail,
            dto.BirthDate,
            dto.Password,
            dto.Role
        );
        _userRepository.Add(newUser);

        LogUserDTO _logUserForRolesString = new LogUserDTO() { Role = (UserRoles)dto.Role};
        string _rolesString = AuditLogger.GetStringRoles(_logUserForRolesString);
        _auditLogger.Log("Alta de usuario","Nombre: " + dto.Name + " | Apellido: " + dto.Surname + " | Mail: " + dto.Mail + " | Rol: " + _rolesString);
    }
    
    public void DeleteUser(String mail)
    {
        _userRepository.DeleteUserByMail(mail);
        _auditLogger.Log("Eliminacion de usuario","Mail: " + mail);
    }

    public void ResetPassword(string mail)
    {
        var user = _userRepository.GetUserByMail(mail);
        UserNotNull(user);
        user.Password = User.HashPassword(SystemConstants.SystemDefaultPassword, user.Salt);
        _auditLogger.Log("Reinicio de contraseña de usuario","Mail: " + mail );
    }
    
    public void ChangePassword(string password, string newPassword, string mail)
    {
        var user = _userRepository.GetUserByMail(mail);
        UserNotNull(user);
        if (!user.VerifyPassword(password))
        {
            throw new ArgumentException("Contraseña actual incorreta");
        }
        ValidatePassword(newPassword);
        if (User.HashPassword(newPassword, user.Salt) == user.Password)
        {
            throw new ArgumentException("La contraseña debe ser distinta a la anterior");
        }

        user.Password = User.HashPassword(newPassword, user.Salt);
        _auditLogger.Log("Cambio de contraseña de usuario","Mail: " + mail);
    }
    
    public void Logout()
    {
        _sessionRepository.ClearCurrentUser();
    }

    public bool UserLoggedIn()
    {
        return (_sessionRepository.GetCurrentSessionUser() != null);
    }
    
    private static void VerifyLogin(LoginDTO dto, User? user)
    {
        if (user == null)
        {
            throw new ArgumentException("No hay un usuario con ese email");
        }
        if(!user.VerifyPassword(dto.Password))
            throw new ArgumentException("La contrasena es incorrecta");
    }
    
    private static void UserNotNull(User? user)
    {
        if (user == null)
        {
            throw new ArgumentNullException("No hay un usuario con ese email");
        }
    }
    
    public static void ValidatePassword(string password)
    {
        if (password.Length < 8)
            throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");
        if (!password.Any(char.IsUpper))
            throw new ArgumentException("La contraseña debe tener al menos una mayúscula.");
        if (!password.Any(char.IsLower))
            throw new ArgumentException("La contraseña debe tener al menos una minuscula.");
        if (!password.Any(char.IsDigit))
            throw new ArgumentException("La contraseña debe contener al menos un número.");
        if (!password.Any(c => !char.IsLetterOrDigit(c)))
            throw new ArgumentException("La contraseña debe contener al menos un carácter especial.");
    }

    private void ValidateSurname(string surname)
    {
        if (IsEmpty(surname))
            throw new NullReferenceException("El apellido no puede estar vacío.");
        if (!IsLetterOnly(surname))
            throw new ArgumentException("El apellido solo puede contener letras.");
    }
    private void ValidateName(string name)
    {
        if (IsEmpty(name))
            throw new NullReferenceException("El nombre no puede estar vacío.");
        if (!IsLetterOnly(name))
            throw new ArgumentException("El nombre solo puede contener letras.");
    }
    public bool IsEmpty(string String)
    {
        return string.IsNullOrEmpty(String);
    }
    public bool IsLetterOnly(string String)
    {
        return String.All(char.IsLetter);
    }
    
    private static void ValidateDate(DateTime birthDate)
    {
        if (birthDate > DateTime.Now)
            throw new ArgumentException("La fecha no puede ser posterior a la actual");
        var oldestDate = new DateTime(1900, 1, 1);
        if(birthDate < oldestDate)
            throw new ArgumentException("La fecha no puede ser menor al 1/1/1900.");
    }

}
