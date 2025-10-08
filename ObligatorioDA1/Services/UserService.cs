using Domain;
using DTOs;
using Repositories;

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
        //validador mail login
        if (user == null)
        {
            throw new ArgumentException("No hay un usuario con ese email");
        }
        //validador password login
        /*dto.Password = User.HashPassword(user.Password, user.Salt);
        if(dto.Password != user.Password)
            throw new ArgumentException("La contrasena es incorrecta");*/
        
        var userDto = new GetUserDTO
        {
            Name = user.Name,
            Surname = user.Surname,
            Mail = user.Mail,
            BirthDate = user.BirthDate,
            Password = user.Password,
            Role = user.Role
        };
        return userDto;
    }
    
    public GetUserDTO GetUserByMail(string mail)
    {
        var user = _userRepository.GetUserByMail(mail);
        if (user == null) throw new ArgumentNullException("No hay un usuario con ese email");
        return new GetUserDTO
        {
            Name = user.Name,
            Surname = user.Surname,
            Mail = user.Mail,
            BirthDate = user.BirthDate,
            Role = user.Role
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
                Role = user.Role,
                BirthDate = user.BirthDate,
            }).ToList();
    }
    
    
    public UpdateUserDTO UpdateUser(UpdateUserDTO dto, string mail)
    {
        var user = _userRepository.GetUserByMail(mail);
        if (user == null)
            throw new ArgumentNullException("No hay un usuario con ese email");
        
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
    
    public void DeleteUser(String mail)
    {
        _userRepository.DeleteUserByMail(mail);
    }



}
