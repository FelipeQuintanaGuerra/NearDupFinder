using Domain;
using DTOs;
using Repositories;
using Utils;

namespace Services;

public class UserService
{
    private readonly UserRepository _userRepository;
    public UserService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    
    public GetUserDTO Login(LoginDTO dto)
    {
        var user = _userRepository.GetUserByMail(dto.Mail);
        VerifyLogin(dto, user);

        var userDto = new GetUserDTO
        {
            Name = user._name,
            Surname = user._surname,
            Mail = user._mail,
            BirthDate = user._birthDate,
            Password = user._password,
            IsAdmin = user._isAdmin
        };
        return userDto;
    }
    
    public GetUserDTO GetUserByMail(string mail)
    {
        var user = _userRepository.GetUserByMail(mail);
        UserNotNull(user); 
        return new GetUserDTO
        {
            Name = user._name,
            Surname = user._surname,
            Mail = user._mail,
            BirthDate = user._birthDate,
            IsAdmin = user._isAdmin
        };
    }
    
    public List<GetUserDTO> GetAllUsers()
    {
        return _userRepository.GetAll()
            .Select(user => new GetUserDTO
            {
                Name = user._name,
                Surname = user._surname,
                Mail = user._mail,
                IsAdmin = user._isAdmin,
                BirthDate = user._birthDate,
            }).ToList();
    }
    
    public UpdateUserDTO UpdateUser(UpdateUserDTO dto, string mail)
    {
        var user = _userRepository.GetUserByMail(mail);
        UserNotNull(user);
        
        user._name = dto.Name;
        user._surname = dto.Surname;
        user._mail = dto.Mail;
        user._birthDate = dto.BirthDate;

        return new UpdateUserDTO
        {
            Mail = user._mail,
            Name = user._name,
            Surname = user._surname,
            BirthDate = user._birthDate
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
        user._password = SystemConstants.SystemDefaultPassword;
    }
    public void ChangePassword(string password, string newPassword, string mail)
    {
        var user = _userRepository.GetUserByMail(mail);
        UserNotNull(user);
        if (password != user._password)
        {
            throw new ArgumentException("Contraseña actual incorreta");
        }
        Functions.ValidatePassword(newPassword);
        if (newPassword == user._password)
        {
            throw new ArgumentException("La contraseña debe ser distinta a la anterior");
        }

        user._password = newPassword;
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
}
