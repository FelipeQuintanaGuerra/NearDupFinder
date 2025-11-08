using Domain;

namespace DTOs;

public class CreateUserDTO
{
    public string Name {get; set;}
    public string Surname {get; set;}
    public string Mail {get; set;}
    public DateTime BirthDate {get; set;}
    public string Password {get; set;}
    public UserRoles Role {get; set;}
}