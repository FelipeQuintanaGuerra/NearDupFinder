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
        var user = _userRepository.GetUserByEmail(dto.Mail);
        if (user == null)
        {
            throw new ArgumentException("No hay un usuario con ese email");
        }

        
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

}
