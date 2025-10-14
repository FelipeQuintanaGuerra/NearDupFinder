using Domain;
using DTOs;
using Repositories;
using Utils;

namespace Services;

public class UserService
{
    private readonly UserRepository _userRepository;
    private readonly SessionRepository _sessionRepository;
    public UserService(UserRepository userRepository, SessionRepository sessionRepository)
    {
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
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
            IsReviewer = user.IsReviewer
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
        
        user.Name = dto.Name;
        user.Surname = dto.Surname;
        user.Mail = dto.Mail;
        user.BirthDate = dto.BirthDate;

        return new UpdateUserDTO
        {
            Mail = user.Mail,
            Name = user.Name,
            Surname = user.Surname,
            BirthDate = user.BirthDate
        };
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
    }
    
    public void DeleteUser(String mail)
    {
        _userRepository.DeleteUserByMail(mail);
    }

    public void ResetPassword(string mail)
    {
        var user = _userRepository.GetUserByMail(mail);
        UserNotNull(user);
        user.Password = User.HashPassword(SystemConstants.SystemDefaultPassword, user.Salt);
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
        if (newPassword == user.Password)
        {
            throw new ArgumentException("La contraseña debe ser distinta a la anterior");
        }

        user.Password = User.HashPassword(newPassword, user.Salt);
    }
    
    public void Logout()
    {
        _sessionRepository.ClearCurrentUser();
    }

    public bool UserLoggedIn()
    {
        return (_sessionRepository.GetCurrentSessionUser() != null);
    }
    

    
    //Funciones auxiliares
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

}
